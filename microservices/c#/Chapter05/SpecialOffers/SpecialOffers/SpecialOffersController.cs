namespace SpecialOffers.SpecialOffers
{
  using System;
  using System.Collections.Concurrent;
  using Events;
  using Microsoft.AspNetCore.Mvc;

  [Route("/offers")]
  public class SpecialOffersController : ControllerBase
  {
    private readonly IEventStore eventStore;
    private static readonly ConcurrentDictionary<int, Offer> Offers = new();
    private static int lastOfferId = -1;
    // 変更とイベントの登録を、まとめて1つずつ進める。
    // 別々に行うと、削除したオファーが同時の更新で復活したり、変更とイベントの順番が入れ替わったりする。
    private static readonly object Gate = new();

    public SpecialOffersController(IEventStore eventStore) => this.eventStore = eventStore;

    [HttpGet("{id:int}")]
    public ActionResult<Offer> GetOffer(int id) =>
      Offers.TryGetValue(id, out var offer)
        ? Ok(offer)
        : NotFound();
    
    [HttpPost("")]
    public ActionResult<Offer> CreateOffer([FromBody] Offer offer)
    {
      if (offer == null)
        return BadRequest();
      var newUser = NewOffer(offer);
      return Created(new Uri($"/offers/{newUser.Id}", UriKind.Relative), newUser);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Offer> UpdateOffer(int id, [FromBody] Offer offer)
    {
      if (offer == null)
        return BadRequest();
      lock (Gate)
      {
        if (!Offers.TryGetValue(id, out var oldOffer))
          return NotFound();
        var offerWithId = offer with {Id = id};
        Offers[id] = offerWithId;
        this.eventStore.RaiseEvent("SpecialOfferUpdated", new { OldOffer = oldOffer, NewOffer = offerWithId });
        return offerWithId;
      }
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteOffer(int id)
    {
      lock (Gate)
      {
        if (!Offers.TryRemove(id, out var offer))
          return NotFound();
        this.eventStore.RaiseEvent("SpecialOfferRemoved", new { Offer = offer });
        return Ok();
      }
    }

    private Offer NewOffer(Offer offer)
    {
      lock (Gate)
      {
        // 件数を番号に使うと、削除した後に番号が重なる。
        var newOffer = offer with {Id = ++lastOfferId};
        Offers[newOffer.Id] = newOffer;
        this.eventStore.RaiseEvent("SpecialOfferCreated", newOffer);
        return newOffer;
      }
    }
  }

  public record Offer(string Description, int Id);
}