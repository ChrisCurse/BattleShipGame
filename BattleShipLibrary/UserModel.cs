using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipLibrary
{
    public class UserModel
    {
        public UserModel(string name, int numberOfSpaces)
        {
            UserName = name;
            UserGrid = new GridModel(numberOfSpaces);
        }
        public string UserName { get; set; }
        public List<GridSpot> ShipLocations { get; set; }
        public List<GridSpot> ShotList { get; set; }
        public List<GridSpot> RemainingFleet { get { return ShipLocations.Where(x => x.Status == Status.Ship).ToList(); } }
        public List<GridSpot> Casualties { get{ return ShipLocations.Where(x => x.Status == Status.Hit).ToList(); } }
        public List<GridSpot> MissedShots { get{ return ShotList.Where(x => x.Status == Status.Miss).ToList(); } }
        public List<GridSpot> HitShots { get{ return ShotList.Where(x => x.Status == Status.Hit).ToList(); } }

        public GridModel UserGrid { get; private set; }
    }
}
