using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BlazorTest.Shared
{
    public class DecimalProperty : BaseProperty
    {
        public DecimalProperty(string value) : base(value)
        {
            //このコードは、asmでは動作しない。⇒嘘です。動作します。
            //if (decimal.TryParse(value, out decimal ret)) Decimal = ret;

        }

        public decimal? Decimal { get; set; } = null;

        /// <summary>
        /// 数値に変換する。小数点は「.」で、桁区切りは使えない（HTMLのtype="number"の形式）。
        /// 実行環境の言語の設定に任せると、「100.0」が、画面では100、サーバーでは1000になることがある。
        /// </summary>
        public static bool TryParse(string value, out decimal result) =>
            decimal.TryParse(value,
                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out result);

        public string Format { get; set; }

        public int PositiveDigit { get; set; }
        public int DecimalDigit { get; set; }

        public string ToString(string format = null)
        {
            if (format == null)
                if (Format == null)
                    return Decimal?.ToString("#,##0");
                else
                    return Decimal?.ToString(Format);
            else
                return Decimal?.ToString(format);
        }

        public override string Validate()
        {
            if (IsRequired == true)
            {
                if (InputValue.TrimEnd().Length == 0)
                    throw new ApplicationException($"{Facade.NilStr("{0}は、", Name)}必須入力です。入力してください。");
            }
            if (InputValue.Length > 0)

                if (TryParse(InputValue, out decimal ret))
                {
                    if (PositiveDigit > 0 && Math.Abs(ret) >= (decimal)Math.Pow(10, PositiveDigit))
                        throw new ApplicationException($"{Facade.NilStr("{0}は、", Name)}整数部を{PositiveDigit}桁以内で入力してください。入力内容={InputValue}");
                    if (decimal.Round(ret, DecimalDigit) != ret)
                        throw new ApplicationException($"{Facade.NilStr("{0}は、", Name)}小数部を{DecimalDigit}桁以内で入力してください。入力内容={InputValue}");
                    Decimal = ret;
                }
                else
                    throw new ApplicationException($"{Facade.NilStr("{0}を", Name)}数値として解釈できませんでした。入力内容={InputValue}");

            //TODO:整数桁のチェック


            //TODO:少数桁のチェック


            return InputValue;
        }
    }
}
