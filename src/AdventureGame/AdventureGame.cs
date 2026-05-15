namespace AdventureGame;

public class AdventureGame
{
	public readonly string GO_NORTH = "W";
	public readonly string GO_SOUTH = "S";
	public readonly string GO_EAST = "D";
	public readonly string GO_WEST = "A";
	public readonly string GET_LAMP = "L";
	public readonly string GET_KEY = "K";
	public readonly string OPEN_CHEST = "O";
	public readonly string QUIT = "Q";

	private Adventurer adventurer;
	private Room[,] dungeon;

	private int aRow;
	private int aCol;

	private int exitRow;
	private int exitCol;

	private int grueRow;
	private int grueCol;

	private bool isChestOpen;
	private bool hasPlayerQuit;
	private bool isAdventureAlive;
	private bool isGrueAwake;

	private string lastDirection;

	public AdventureGame()
	{

	}

	public void Start()
	{
		Init();

		ShowGameStartScreen();

		string input;

		do
		{
			ShowScene();

			ShowMap();

			do
			{
				ShowInputOptions();

				input = GetInput();
			}
			while(!IsValidInput(input));

			ProcessInput(input);

			UpdateGameState();
		}
		while(!IsGameOver());

		ShowGameOverScreen();
	}

	private void Init()
	{
		adventurer = new Adventurer();

		LoadDungeon("Dungeon1.txt");

		isChestOpen = false;
		hasPlayerQuit = false;
		isAdventureAlive = true;
		isGrueAwake = false;

		lastDirection = string.Empty;
	}

	private void ShowGameStartScreen()
	{
		Console.WriteLine("Welcome to Adventure Game!");
	}

	private void ShowScene()
	{
		var r = dungeon[aRow, aCol];

		if(adventurer.HasLamp() || r.IsLit())
		{
			Console.WriteLine(r.GetDescription());
		}
		else
		{
			Console.WriteLine("This room is pitch black!");
		}
	}

	private void ShowMap()
	{
		Console.WriteLine();
		Console.WriteLine("DUNGEON MAP");
		Console.WriteLine("------------------------------------------------------------");

		for(int r = 0; r < 8; r++)
		{
			// TOP OF BOXES
			for(int c = 0; c < 8; c++)
			{
				Console.Write("+---+");

				if(c < 7)
					Console.Write("---");
			}

			Console.WriteLine();

			// ROOM CONTENT
			for(int c = 0; c < 8; c++)
			{
				string symbol = " ";

				if(r == aRow && c == aCol)
					symbol = "P";
				else if(r == exitRow && c == exitCol)
					symbol = "E";
				else if(r == grueRow && c == grueCol)
					symbol = "G";
				else if(dungeon[r, c].HasChest())
					symbol = "C";
				else if(dungeon[r, c].HasKey())
					symbol = "K";
				else if(dungeon[r, c].HasLamp())
					symbol = "L";

				Console.Write($"| {symbol} |");

				if(c < 7)
					Console.Write("---");
			}

			Console.WriteLine();

			// CONNECTIONS
			if(r < 7)
			{
				for(int c = 0; c < 8; c++)
				{
					Console.Write("+---+");

					if(c < 7)
						Console.Write("---");
				}

				Console.WriteLine();

				for(int c = 0; c < 8; c++)
				{
					Console.Write("  |  ");

					if(c < 7)
						Console.Write("   ");
				}

				Console.WriteLine();
			}
		}

		// FINAL BOTTOM
		for(int c = 0; c < 8; c++)
		{
			Console.Write("+---+");

			if(c < 7)
				Console.Write("---");
		}

		Console.WriteLine();

		Console.WriteLine();
		Console.WriteLine($"Player Coordinates: [{aRow},{aCol}]");

		int nextGrueRow = grueRow;
		int nextGrueCol = grueCol;

		if(isGrueAwake)
		{
			if(grueRow < aRow)
				nextGrueRow++;
			else if(grueRow > aRow)
				nextGrueRow--;
			else if(grueCol < aCol)
				nextGrueCol++;
			else if(grueCol > aCol)
				nextGrueCol--;
		}

		Console.WriteLine($"Grue Current Position: [{grueRow},{grueCol}]");
		Console.WriteLine($"Grue Next Move: [{nextGrueRow},{nextGrueCol}]");

		Console.WriteLine();
		Console.WriteLine("Legend:");
		Console.WriteLine("P = Player");
		Console.WriteLine("E = Exit");
		Console.WriteLine("G = Grue");
		Console.WriteLine("C = Chest");
		Console.WriteLine("K = Key");
		Console.WriteLine("L = Lamp");

		Console.WriteLine();
	}

	private void ShowInputOptions()
	{
		string options = ""
		+ $"GO NORTH [{GO_NORTH}] | GO EAST [{GO_EAST}] | GET LAMP [{GET_LAMP}] | OPEN CHEST [{OPEN_CHEST}]\n"
		+ $"GO SOUTH [{GO_SOUTH}] | GO WEST [{GO_WEST}] | GET KEY  [{GET_KEY}] | QUIT       [{QUIT}]\n"
		+ $"> ";

		Console.Write(options);
	}

	private string GetInput()
	{
		return Console.ReadLine()!.ToUpper();
	}

	private bool IsValidInput(string input)
	{
		string[] validInputs =
		{
			GO_NORTH,
			GO_SOUTH,
			GO_EAST,
			GO_WEST,
			GET_LAMP,
			GET_KEY,
			OPEN_CHEST,
			QUIT
		};

		if(!validInputs.Contains(input))
		{
			Console.WriteLine("ERROR: Invalid input. Please try again.");
			return false;
		}

		return true;
	}

	private void ProcessInput(string input)
	{
		Room r = dungeon[aRow, aCol];

		if(!adventurer.HasLamp() && !r.IsLit() && input != lastDirection)
		{
			Console.WriteLine("You got eaten alive by the Grue!");
			isAdventureAlive = false;
		}
		else if(input == GO_NORTH)
		{
			GoNorth(r);
		}
		else if(input == GO_SOUTH)
		{
			GoSouth(r);
		}
		else if(input == GO_EAST)
		{
			GoEast(r);
		}
		else if(input == GO_WEST)
		{
			GoWest(r);
		}
		else if(input == GET_LAMP)
		{
			GetLamp(r);
		}
		else if(input == GET_KEY)
		{
			GetKey(r);
		}
		else if(input == OPEN_CHEST)
		{
			OpenChest(r);
		}
		else
		{
			Quit();
		}
	}

	private void UpdateGameState()
	{
		if(isGrueAwake)
		{
			// MOVE ROW FIRST
			if(grueRow < aRow)
			{
				grueRow++;
			}
			else if(grueRow > aRow)
			{
				grueRow--;
			}
			// THEN MOVE COLUMN
			else if(grueCol < aCol)
			{
				grueCol++;
			}
			else if(grueCol > aCol)
			{
				grueCol--;
			}

			if(grueRow == aRow && grueCol == aCol)
			{
				Console.WriteLine("The Grue caught you!");
				isAdventureAlive = false;
			}
		}
	}

	private bool IsGameOver()
	{
		bool playerWon =
			isChestOpen &&
			aRow == exitRow &&
			aCol == exitCol;

		return playerWon || hasPlayerQuit || !isAdventureAlive;
	}

	private void ShowGameOverScreen()
	{
		if(isAdventureAlive && isChestOpen &&
		   aRow == exitRow && aCol == exitCol)
		{
			Console.WriteLine("You escaped the dungeon with the treasure!");
		}
		else
		{
			Console.WriteLine("Game Over!");
		}
	}

	private void GoNorth(Room r)
	{
		if(r.HasNorth())
		{
			aRow -= 1;
			lastDirection = GO_SOUTH;
		}
		else
		{
			Console.WriteLine("You cannot go north!");
		}
	}

	private void GoSouth(Room r)
	{
		if(r.HasSouth())
		{
			aRow += 1;
			lastDirection = GO_NORTH;
		}
		else
		{
			Console.WriteLine("You cannot go south!");
		}
	}

	private void GoEast(Room r)
	{
		if(r.HasEast())
		{
			aCol += 1;
			lastDirection = GO_WEST;
		}
		else
		{
			Console.WriteLine("You cannot go east!");
		}
	}

	private void GoWest(Room r)
	{
		if(r.HasWest())
		{
			aCol -= 1;
			lastDirection = GO_EAST;
		}
		else
		{
			Console.WriteLine("You cannot go west!");
		}
	}

	private void GetLamp(Room r)
	{
		if(r.HasLamp())
		{
			Console.WriteLine("You got the lamp!");
			adventurer.SetLamp(true);
			r.SetLamp(false);
		}
		else
		{
			Console.WriteLine("There is no lamp in this room.");
		}
	}

	private void GetKey(Room r)
	{
		if(r.HasKey())
		{
			Console.WriteLine("You got the key!");
			adventurer.SetKey(true);
			r.SetKey(false);
		}
		else
		{
			Console.WriteLine("There is no key in this room.");
		}
	}

	private void OpenChest(Room r)
	{
		if(r.HasChest())
		{
			if(adventurer.HasKey())
			{
				Console.WriteLine("You got the treasure!");
				Console.WriteLine("The Grue has awakened!");

				isChestOpen = true;
				isGrueAwake = true;
			}
			else
			{
				Console.WriteLine("You do not have the key!");
			}
		}
		else
		{
			Console.WriteLine("There is no chest in this room.");
		}
	}

	private void Quit()
	{
		Console.WriteLine("You quit the game!");
		hasPlayerQuit = true;
	}

	private void LoadDungeon(string fileName)
	{
		string[] lines = File.ReadAllLines(fileName);

		int rows = 8;
		int cols = 8;

		dungeon = new Room[rows, cols];

		for(int r = 0; r < rows; r++)
		{
			for(int c = 0; c < cols; c++)
			{
				Room room = new Room();

				room.SetDescription($"Room [{r},{c}]");

				room.SetLit(true);

				if(r > 0)
					room.SetNorth(true);

				if(r < rows - 1)
					room.SetSouth(true);

				if(c > 0)
					room.SetWest(true);

				if(c < cols - 1)
					room.SetEast(true);

				dungeon[r, c] = room;
			}
		}

		foreach(string line in lines)
		{
			string[] parts = line.Split(' ');

			if(parts.Length < 3)
				continue;

			if(parts[0] == "PLAYER")
			{
				aRow = int.Parse(parts[1]);
				aCol = int.Parse(parts[2]);
			}
			else if(parts[0] == "EXIT")
			{
				exitRow = int.Parse(parts[1]);
				exitCol = int.Parse(parts[2]);
			}
			else if(parts[0] == "LAMP")
			{
				int r = int.Parse(parts[1]);
				int c = int.Parse(parts[2]);

				dungeon[r, c].SetLamp(true);
			}
			else if(parts[0] == "KEY")
			{
				int r = int.Parse(parts[1]);
				int c = int.Parse(parts[2]);

				dungeon[r, c].SetKey(true);
			}
			else if(parts[0] == "CHEST")
			{
				int r = int.Parse(parts[1]);
				int c = int.Parse(parts[2]);

				dungeon[r, c].SetChest(true);
			}
			else if(parts[0] == "GRUE")
			{
				grueRow = int.Parse(parts[1]);
				grueCol = int.Parse(parts[2]);
			}
		}
	}
}