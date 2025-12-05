using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolgozatProject.Tests
{
	[TestFixture]
	internal class DolgozatTest
	{
		static Dolgozat d;

		[SetUp]
		public void SetUp()
		{
			d = new Dolgozat();
		}


		[Test]
		public void NemLehetNulla()
		{


			Assert.Throws<ArgumentException>(() => // Csak ha hibas mukodest varok a fuggvenytol
			{
				d.PontFelvesz(101);
			});
		}

		[Test]
		public void HelyesErtekFelvetel()
		{



			d.PontFelvesz(100);
			Assert.That(d.Pontok.Contains(100));

		}

		[Test]
		public void MindenkiIrt()
		{

			Assert.That(d.MindenkiMegirta(44), Is.True);
		}


		[Test]
		public void NemMindenkiIrt()
		{

			Assert.That(d.MindenkiMegirta(1), Is.False);
		}

		[Test]

		public void VanBukottDiak()
		{
			d.PontFelvesz(10);

			Assert.That(d.Bukas(), Is.EqualTo(1));
		}

		[Test]

		public void VanBukottDiak2()
		{
			d.PontFelvesz(10);
			d.PontFelvesz(10);
			d.PontFelvesz(88);

			Assert.That(d.Bukas(), Is.EqualTo(2));
		}


		[Test]

		public void NincsBukottDiak2()
		{
			d.PontFelvesz(90);
			d.PontFelvesz(100);
			d.PontFelvesz(70);

			Assert.That(d.Bukas(), Is.EqualTo(0));
		}

		[Test]

		public void VanElegseges()
		{
			d.PontFelvesz(51);
			d.PontFelvesz(60);
			d.PontFelvesz(70);

			Assert.That(d.Elegseges, Is.EqualTo(2));
		}


		[Test]

		public void NincsElegseges()
		{
			d.PontFelvesz(78);
			d.PontFelvesz(61);
			d.PontFelvesz(49);

			Assert.That(d.Elegseges, Is.EqualTo(0));
		}

		[Test]

		public void VanKozepes()
		{
			d.PontFelvesz(71);
			d.PontFelvesz(61);
			d.PontFelvesz(49);

			Assert.That(d.Kozepes, Is.EqualTo(1));
		}
		[Test]
		public void NincsKozepes()
		{
			d.PontFelvesz(71);
			d.PontFelvesz(60);
			d.PontFelvesz(100);

			Assert.That(d.Kozepes, Is.EqualTo(0));
		}

		[Test]
		public void VanJo()
		{
			d.PontFelvesz(71);
			d.PontFelvesz(70);
			d.PontFelvesz(81);

			Assert.That(d.Kozepes, Is.EqualTo(1));
		}


		[Test]
		public void NincsJo()
		{
			d.PontFelvesz(100);
			d.PontFelvesz(100);
			d.PontFelvesz(81);

			Assert.That(d.Kozepes, Is.EqualTo(0));
		}

		[Test]
		public void VanJeles()
		{
			d.PontFelvesz(100);
			d.PontFelvesz(60);
			d.PontFelvesz(67);

			Assert.That(d.Kozepes, Is.EqualTo(1));
		}

		[Test]
		public void NincsJeles()
		{
			d.PontFelvesz(80);
			d.PontFelvesz(77);
			d.PontFelvesz(10);

			Assert.That(d.Kozepes, Is.EqualTo(0));
		}


		[Test]
		public void NincsGyanus()
		{
			d.PontFelvesz(0);
			

			Assert.That(d.Gyanus(1), Is.False);
		}

		public void VanGyanus()
		{
			d.PontFelvesz(100);
			d.PontFelvesz(100);


			Assert.That(d.Gyanus(1), Is.True);
		}











	}
}
