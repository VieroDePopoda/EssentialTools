namespace EssentialTools.Models
{
	public interface IDiscountHelper
	{
		decimal ApplyDiscount(decimal totalParam);
	}

	public class DefaultDiscountHelper : IDiscountHelper
	{
		private decimal DiscountSize { get; set; }

		public DefaultDiscountHelper(decimal discountSize)
		{
			DiscountSize = discountSize;
		}

		public decimal ApplyDiscount(decimal totalParam)
		{
			return (totalParam - (DiscountSize / 100m * totalParam));
		}
	}
}
