using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinearAlgebraCsharpe
{
    public class OzVector2D : OzVector
	{
		// constructors
		public OzVector2D(decimal x, decimal y) : base(new decimal[]{x,y})
		{
		}
	};
}
