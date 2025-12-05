namespace DolgozatProject
{
	public class Dolgozat
	{
		List<int> pontok = new List<int>();

		public Dolgozat()
		{

		}

		public List<int> Pontok { get => pontok; set => pontok = value; }


		public void PontFelvesz(int x)
		{
			if(x < -1)
			{
				throw new ArgumentException("A megadott pont nem lehet kissebb mint 0");
				
			}

			if(x > 100)
			{
				throw new ArgumentException("A megadott pont nem lehet nagyobb mint 100");
			}

			pontok.Add(x);


			
		}

		public bool MindenkiMegirta(int x)
		{
				if(x > 1)
				{
					return true;
				}
			

			return false;
		}

		public int Bukas()
		{

			int counter = 0;
			foreach( var item in pontok)
			{
				if(item < 50)
				{
					counter++;
				}
			}

			return counter;
		}

		public int Elegseges()
		{
			int counter = 0;
			foreach (var item in pontok)
			{
				if (item >= 50 && item <= 60)
				{
					counter++;
				}
			}

			return counter;
		}


		public int Kozepes()
		{
			int counter = 0;
			foreach (var item in pontok)
			{
				if (item >= 61 && item <= 70)
				{
					counter++;
				}
			}

			return counter;
		}


		public int Jo()
		{
			int counter = 0;
			foreach (var item in pontok)
			{
				if (item >= 71 && item <= 80)
				{
					counter++;
				}
			}

			return counter;
		}

		public int Jeles()
		{
			int counter = 0;
			foreach (var item in pontok)
			{
				if (item > 81)
				{
					counter++;
				}
			}

			return counter;
		}
		
		public bool Gyanus(int kivalok)
		{
			int counter = 0;

			foreach (var item in pontok)
			{
				if (item > 81)
				{
					counter++;
				}

				
			}

			if (counter > kivalok)
			{
				return true;
			}
			return false;
		}
		
	}
}
