using System.IO;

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
	private bool hasPlayerWon;
	private bool isGrueChasing;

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

		LoadDungeonFromFile("dungeon1.txt");

		isChestOpen = false;
		hasPlayerQuit = false;
		isAdventureAlive = true;
		hasPlayerWon = false;
		isGrueChasing = false;

		lastDirection = string.Empty;
	}

	private void ShowGameStartScreen()
	{
		Console.WriteLine("Welcome to Adventure Game!");
		Console.WriteLine("Find the key, open the chest, and escape through the dungeon exit.");
		Console.WriteLine("After opening the chest, the Grue will start chasing you!");
	}

	private void ShowScene()
	{
		var r = dungeon[aRow, aCol];

		if(adventurer.HasLamp() || r.IsLit())
		{
			Console.WriteLine();
			Console.WriteLine(r.GetDescription());

			if(aRow == exitRow && aCol == exitCol)
			{
				Console.WriteLine("You see the dungeon exit here.");
			}
		}
		else
		{
			Console.WriteLine();
			Console.WriteLine("This room is pitch black!");
		}

		if(isGrueChasing)
		{
			Console.WriteLine($"You hear the Grue moving nearby... Grue position: ({grueRow},{grueCol})");
		}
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
		string[] validInputs = { GO_NORTH, GO_SOUTH, GO_EAST, GO_WEST, GET_LAMP, GET_KEY, OPEN_CHEST, QUIT };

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
		CheckGrueCollision();

		if(!isAdventureAlive)
		{
			return;
		}

		if(isChestOpen && aRow == exitRow && aCol == exitCol)
		{
			hasPlayerWon = true;
			return;
		}

		if(isGrueChasing)
		{
			MoveGrueTowardAdventurer();
			CheckGrueCollision();
		}
	}

	private bool IsGameOver()
	{
		return hasPlayerWon || hasPlayerQuit || !isAdventureAlive;
	}

	private void ShowGameOverScreen()
	{
		Console.WriteLine();

		if(hasPlayerWon)
		{
			Console.WriteLine("You escaped the dungeon with the treasure. You win!");
		}
		else if(hasPlayerQuit)
		{
			Console.WriteLine("You quit the game!");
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
			Console.WriteLine("You cannot go north!\a");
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
			Console.WriteLine("You cannot go south!\a");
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
			Console.WriteLine("You cannot go east!\a");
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
			Console.WriteLine("You cannot go west!\a");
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
				Console.WriteLine("The Grue heard the chest open and is now chasing you!");
				isChestOpen = true;
				isGrueChasing = true;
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

	private void LoadDungeonFromFile(string filePath)
	{
		string[] lines = File.ReadAllLines(filePath);

		int rows = 0;
		int cols = 0;

		foreach(string rawLine in lines)
		{
			string line = rawLine.Trim();

			if(line == string.Empty)
			{
				continue;
			}

			if(line.StartsWith("ROWS="))
			{
				rows = int.Parse(line.Substring("ROWS=".Length));
			}
			else if(line.StartsWith("COLS="))
			{
				cols = int.Parse(line.Substring("COLS=".Length));
			}
		}

		dungeon = new Room[rows, cols];

		for(int row = 0; row < rows; row++)
		{
			for(int col = 0; col < cols; col++)
			{
				dungeon[row, col] = new Room();
				dungeon[row, col].SetDescription($"Room {row},{col}");
			}
		}

		foreach(string rawLine in lines)
		{
			string line = rawLine.Trim();

			if(line == string.Empty)
			{
				continue;
			}

			if(line.StartsWith("ADVENTURER="))
			{
				int[] position = ParsePosition(line.Substring("ADVENTURER=".Length));
				aRow = position[0];
				aCol = position[1];
			}
			else if(line.StartsWith("EXIT="))
			{
				int[] position = ParsePosition(line.Substring("EXIT=".Length));
				exitRow = position[0];
				exitCol = position[1];
			}
			else if(line.StartsWith("LAMP="))
			{
				int[] position = ParsePosition(line.Substring("LAMP=".Length));
				dungeon[position[0], position[1]].SetLamp(true);
			}
			else if(line.StartsWith("KEY="))
			{
				int[] position = ParsePosition(line.Substring("KEY=".Length));
				dungeon[position[0], position[1]].SetKey(true);
			}
			else if(line.StartsWith("CHEST="))
			{
				int[] position = ParsePosition(line.Substring("CHEST=".Length));
				dungeon[position[0], position[1]].SetChest(true);
			}
			else if(line.StartsWith("GRUE="))
			{
				int[] position = ParsePosition(line.Substring("GRUE=".Length));
				grueRow = position[0];
				grueCol = position[1];
			}
			else if(line.StartsWith("ROOM="))
			{
				LoadRoom(line.Substring("ROOM=".Length));
			}
		}
	}

	private int[] ParsePosition(string text)
	{
		string[] parts = text.Split(',');

		int row = int.Parse(parts[0]);
		int col = int.Parse(parts[1]);

		return new int[] { row, col };
	}

	private void LoadRoom(string text)
	{
		string[] parts = text.Split(',');

		int row = int.Parse(parts[0]);
		int col = int.Parse(parts[1]);

		bool isLit = bool.Parse(parts[2]);
		bool hasNorth = bool.Parse(parts[3]);
		bool hasSouth = bool.Parse(parts[4]);
		bool hasEast = bool.Parse(parts[5]);
		bool hasWest = bool.Parse(parts[6]);

		string description = parts[7];

		Room room = dungeon[row, col];

		room.SetLit(isLit);
		room.SetNorth(hasNorth);
		room.SetSouth(hasSouth);
		room.SetEast(hasEast);
		room.SetWest(hasWest);
		room.SetDescription(description);
	}

	private void MoveGrueTowardAdventurer()
	{
		if(grueRow < aRow)
		{
			grueRow++;
		}
		else if(grueRow > aRow)
		{
			grueRow--;
		}
		else if(grueCol < aCol)
		{
			grueCol++;
		}
		else if(grueCol > aCol)
		{
			grueCol--;
		}

		Console.WriteLine($"The Grue moves to ({grueRow},{grueCol}).");
	}

	private void CheckGrueCollision()
	{
		if(aRow == grueRow && aCol == grueCol)
		{
			Console.WriteLine("The Grue caught you!");
			isAdventureAlive = false;
		}
	}

	private void Quit()
	{
		Console.WriteLine("You quit the game!");
		hasPlayerQuit = true;
	}
}