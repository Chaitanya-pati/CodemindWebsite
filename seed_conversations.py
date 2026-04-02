import urllib.request
import urllib.error
import json
import time

BASE_URL = "http://localhost:5000/Home/Chat"

BUSINESSMEN = [
    {
        "name": "Ramesh – Kirana Store, Belgaum",
        "turns": [
            "hello",
            "I have a small kirana shop, billing is all done by hand, customers sometimes run away without paying and I lose track",
            "how much would it cost to fix all this with software"
        ]
    },
    {
        "name": "Suresh – Restaurant, Hubli",
        "turns": [
            "hi",
            "I run a restaurant, we have dine in and parcel both, orders get mixed up in kitchen and billing takes too long",
            "we do around 200 orders a day, is that big or small for you"
        ]
    },
    {
        "name": "Mohan – Hotel, Goa",
        "turns": [
            "hello there",
            "I own a small hotel with 25 rooms, right now booking is done over phone and we keep forgetting who checked in and who didnt",
            "I also want guests to be able to book online directly without calling"
        ]
    },
    {
        "name": "Anil – Petrol Pump, Dharwad",
        "turns": [
            "hey",
            "I run a petrol pump, staff keeps making mistakes in daily cash reporting and I cant trust the numbers",
            "can you make something so I can check sales from my phone at home"
        ]
    },
    {
        "name": "Kavitha – Pharmacy, Mysore",
        "turns": [
            "hi",
            "I have a medical shop, medicines expire and I dont know until customer returns them, stock is a mess",
            "how long does it take to build this type of system"
        ]
    },
    {
        "name": "Rajesh – Tailoring Shop, Bijapur",
        "turns": [
            "hello",
            "I run a tailoring shop, I take orders from customers and forget delivery dates sometimes, very embarrassing",
            "I want something simple on mobile so I can check orders anytime"
        ]
    },
    {
        "name": "Basavaraj – Auto Spare Parts, Gadag",
        "turns": [
            "hi there",
            "I sell auto parts, sometimes I sell an item that is not in stock because I dont know what I have, customers get angry",
            "how much for just the stock tracking part"
        ]
    },
    {
        "name": "Prakash – Timber Shop, Shimoga",
        "turns": [
            "hello",
            "timber business, we sell wood and plywood, billing is in register, no proper record of who owes money",
            "I have two workers, does that matter"
        ]
    },
    {
        "name": "Manjunath – Furniture Manufacturer, Davangere",
        "turns": [
            "hi",
            "I make furniture, we get orders from shops and track everything in a notebook, sometimes orders get delayed because nobody follows up",
            "I want to know which order is pending and which is done at any time"
        ]
    },
    {
        "name": "Shivappa – Rice Mill, Raichur",
        "turns": [
            "hello",
            "I have a rice mill, paddy comes in and rice goes out, I want to track how much paddy becomes how much rice daily",
            "also I want to track which vehicle brought paddy from which farmer"
        ]
    },
    {
        "name": "Hanumantha – Flour Mill, Koppal",
        "turns": [
            "hi",
            "my flour mill grinds wheat and other grains for local farmers, I want to track daily grinding and payments",
            "some farmers pay later, how do I track who owes what"
        ]
    },
    {
        "name": "Veeresh – Construction, Bellary",
        "turns": [
            "hello",
            "I do civil construction work, I have 4 ongoing sites, tracking material usage and labour payment is very difficult",
            "can I get daily reports on my phone"
        ]
    },
    {
        "name": "Usha – School, Bidar",
        "turns": [
            "hi",
            "I run a primary school with 300 students, fee collection is done manually, parents come and we write in register",
            "some parents pay late and we forget to follow up, I want automated reminders"
        ]
    },
    {
        "name": "Deepak – Coaching Centre, Gulbarga",
        "turns": [
            "hello",
            "I run coaching classes for 10th and PUC students, about 150 students, attendance is taken on paper",
            "parents keep asking how their child is doing and I have no easy way to tell them"
        ]
    },
    {
        "name": "Anita – Gym, Mangalore",
        "turns": [
            "hi",
            "I own a gym, members pay monthly but some forget and I have to keep reminding them personally which is awkward",
            "I also want to track which machines are being used most"
        ]
    },
    {
        "name": "Rekha – Beauty Parlour, Udupi",
        "turns": [
            "hello",
            "I have a beauty parlour, customers book appointments over whatsapp and I keep missing some, very chaotic",
            "can I get an app where customers book their slot themselves"
        ]
    },
    {
        "name": "Santhosh – Dry Cleaning, Tumkur",
        "turns": [
            "hi",
            "I do laundry and dry cleaning, customer gives clothes and comes back after 3 days but sometimes things get mixed up",
            "I want to give customer a token and track their items properly"
        ]
    },
    {
        "name": "Vijaya – Travel Agency, Bangalore",
        "turns": [
            "hello",
            "I run a small travel agency, booking is done over phone and whatsapp, no proper record of trips and payments",
            "customers ask for receipts and I have to search through messages to find their booking"
        ]
    },
    {
        "name": "Nagaraj – Taxi Service, Mysore",
        "turns": [
            "hi",
            "I have 12 taxis, drivers call me for bookings and I coordinate over phone, very stressful and sometimes trips get missed",
            "I want a simple app where driver gets notification for booking"
        ]
    },
    {
        "name": "Kiran – Courier, Hassan",
        "turns": [
            "hello",
            "small courier business, I pick and deliver parcels in the city, customers keep calling to ask where their parcel is",
            "I want to send them updates automatically without me calling each one"
        ]
    },
    {
        "name": "Mahesh – Real Estate, Pune",
        "turns": [
            "hi",
            "I am a real estate agent, I have many clients looking for property and I forget to follow up with them on time",
            "I lose deals because I forget to call back, can you help track this"
        ]
    },
    {
        "name": "Laxmibai – Jewellery Shop, Solapur",
        "turns": [
            "hello",
            "I sell gold and silver jewellery, stock tracking is done in a notebook, I have 5 staff and sometimes items go missing without record",
            "how much for a billing and stock system"
        ]
    },
    {
        "name": "Vinod – Mobile Shop, Kolhapur",
        "turns": [
            "hi",
            "I sell mobile phones and accessories, I have 3 shops, comparing stock across all 3 is a headache",
            "I want to see all 3 shops from one screen"
        ]
    },
    {
        "name": "Pradeep – Electronics Shop, Sangli",
        "turns": [
            "hello",
            "electronics shop, I give products on credit to regular customers and tracking who owes how much is very difficult",
            "can you also track warranty dates for items I sell"
        ]
    },
    {
        "name": "Santosh – Printing Press, Nashik",
        "turns": [
            "hi",
            "printing press business, clients give print jobs and I manage everything on paper, sometimes jobs are delayed because I lose track",
            "also payment from clients comes late, I want to know who has pending payment"
        ]
    },
    {
        "name": "Meera – Bakery, Pune",
        "turns": [
            "hello",
            "I run a bakery, we take bulk orders for events and weddings, sometimes I forget an order or mix up quantities",
            "I want to track daily production and which orders are due"
        ]
    },
    {
        "name": "Girish – Ice Cream Shop, Belgaum",
        "turns": [
            "hi",
            "I have an ice cream parlour with 3 outlets, every day someone calls me asking how much stock is left, I want to see this myself",
            "also daily sales report from each outlet"
        ]
    },
    {
        "name": "Chandru – Sweet Shop, Dharwad",
        "turns": [
            "hello",
            "sweet shop, we make sweets fresh daily, I want to track how much raw material was used and how much sweet was made",
            "also online orders have started coming, how do I manage that"
        ]
    },
    {
        "name": "Ramu – Cold Storage, Bijapur",
        "turns": [
            "hi",
            "I have a cold storage facility, farmers store their produce with me and I charge per day, tracking whose goods are inside is done manually",
            "sometimes disputes happen about how long they stored, I need a proper record"
        ]
    },
    {
        "name": "Eranna – Cotton Ginning, Raichur",
        "turns": [
            "hello",
            "cotton ginning factory, cotton comes in from farmers and lint and seed goes out, I want to track input output and payments to farmers",
            "I also pay farmers by weight, can that be automated"
        ]
    },
    {
        "name": "Shiva – Steel Fabrication, Hubli",
        "turns": [
            "hi",
            "steel fabrication, I get job orders from construction sites, tracking material used per job and billing the client is very manual",
            "sometimes I underquote because I dont know exact material cost"
        ]
    },
    {
        "name": "Fakir – Packaging Company, Belgaum",
        "turns": [
            "hello",
            "I make packaging boxes for industries, raw material is cardboard and ink, I want to track job orders and material consumption",
            "my biggest issue is I never know if a job is profitable or not"
        ]
    },
    {
        "name": "Nasreen – Garment Export, Bangalore",
        "turns": [
            "hi",
            "I do garment export, I have tailors working and buyers from other countries, tracking which order is in which stage is very hard",
            "buyers send emails and I have to manually update things, can you automate this"
        ]
    },
    {
        "name": "Gopala – Dairy, Dharwad",
        "turns": [
            "hello",
            "I collect milk from farmers and supply to a dairy company, daily I collect from 80 farmers and pay them based on fat content",
            "right now everything is in a register, mistakes happen in calculation"
        ]
    },
    {
        "name": "Yellappa – Cattle Feed Factory, Koppal",
        "turns": [
            "hi",
            "I make cattle feed, raw materials like groundnut husk and maize come in, mixed and packed, I want to track batch production",
            "also I supply to dealers on credit, tracking outstanding is big issue"
        ]
    },
    {
        "name": "Venkat – Poultry Farm, Kolar",
        "turns": [
            "hello",
            "poultry farm with 20000 birds, tracking daily mortality, egg production and feed consumption is done by staff in notebook",
            "I want to see daily report on my mobile without coming to farm"
        ]
    },
    {
        "name": "Hussain – Fish Market, Mangalore",
        "turns": [
            "hi",
            "fish wholesale business, boats bring fish and I sell to retailers, price changes daily, billing is all on paper",
            "payments from retailers come 3 to 7 days later, tracking who owes what is headache"
        ]
    },
    {
        "name": "Narayana – Vegetable Wholesale, Shimoga",
        "turns": [
            "hello",
            "vegetable wholesale, I buy from farmers in morning and sell to shopkeepers, every day 100+ transactions all in cash, no proper record",
            "at end of month I cant calculate my actual profit"
        ]
    },
    {
        "name": "Kamala – Fruit Shop, Davangere",
        "turns": [
            "hi",
            "fruit retail shop, I sell fruits at the market, I want to track daily sales and which fruits sell most",
            "I also want to know when to order more before stock runs out"
        ]
    },
    {
        "name": "Imran – Event Management, Belgaum",
        "turns": [
            "hello",
            "I do event management, weddings and corporate events, managing vendors, payments and timelines for each event is very confusing",
            "I have 5 events happening this month and I keep forgetting what needs to be done for each"
        ]
    },
    {
        "name": "Seema – Wedding Planner, Hubli",
        "turns": [
            "hi",
            "wedding planner, I coordinate with caterer photographer decorator and venue all at once, everything is on whatsapp",
            "clients keep asking for updates and I dont have a proper way to show them progress"
        ]
    },
    {
        "name": "Arjun – Security Agency, Bangalore",
        "turns": [
            "hello",
            "security agency, I deploy guards at various sites, tracking attendance of guards at different locations is big problem",
            "clients ask me for attendance proof and I have to collect from all sites manually"
        ]
    },
    {
        "name": "Rakesh – Pest Control, Mysore",
        "turns": [
            "hi",
            "pest control services, I send technicians to homes and offices, scheduling and tracking which job is done by which technician is messy",
            "customers also dont get reminders for next service which is due every 3 months"
        ]
    },
    {
        "name": "Shariff – Electrical Shop, Bidar",
        "turns": [
            "hello",
            "electrical shop selling wires switches fans and lights, I give credit to electricians who buy regularly, outstanding amount keeps growing",
            "also I want to track which brand sells most so I can stock properly"
        ]
    },
    {
        "name": "Umesh – Hardware Shop, Gulbarga",
        "turns": [
            "hi",
            "plumbing and hardware shop, around 2000 different items, managing stock is impossible without software",
            "also sometimes supplier sends wrong items and I have no record to complain"
        ]
    },
    {
        "name": "Channabasappa – Car Dealership, Belgaum",
        "turns": [
            "hello",
            "car showroom, I sell new and second hand cars, tracking test drives enquiries and follow ups is all manual",
            "sales team doesnt follow up properly and deals fall through"
        ]
    },
    {
        "name": "Ravi – Two Wheeler Dealership, Dharwad",
        "turns": [
            "hi",
            "bike showroom, I have 4 staff, managing spare parts inventory and service schedule for customer bikes is very difficult",
            "customers bring their bike for service and we forget to call them when it is ready"
        ]
    },
    {
        "name": "Sujata – Driving School, Hubli",
        "turns": [
            "hello",
            "I run a driving school, students pay fees and take lessons, managing schedule for 3 cars and 2 instructors is chaotic",
            "also I want to track student progress and send them updates"
        ]
    },
    {
        "name": "Dr. Suresh – Clinic, Belgaum",
        "turns": [
            "hi",
            "I am a doctor running a small clinic, patients come without appointments and waiting is long, records are on paper files",
            "I want patients to book appointment online and their history to be on computer"
        ]
    },
    {
        "name": "Dr. Fatima – Nursing Home, Bijapur",
        "turns": [
            "hello",
            "I run a nursing home with 20 beds, billing for patients is manually calculated, very error prone",
            "I also want lab reports and medicine stock tracked in the same system"
        ]
    },
    {
        "name": "Prabhu – Diagnostic Lab, Mysore",
        "turns": [
            "hi",
            "diagnostic lab, we do blood tests and urine tests, reports are typed and printed manually",
            "can you make it so reports are generated automatically and sent to patients on whatsapp"
        ]
    },
    {
        "name": "Sunita – Optician, Tumkur",
        "turns": [
            "hello",
            "I sell spectacles and contact lenses, customer prescription is written in a register",
            "I want to message the customer when their lenses are due for replacement after 6 months"
        ]
    },
    {
        "name": "Ramaiah – Accounting Firm, Bangalore",
        "turns": [
            "hi",
            "I am a chartered accountant managing books for 60 small businesses, I want to manage all client files from one dashboard",
            "GST filing deadlines are coming and I need reminders for each client separately"
        ]
    },
    {
        "name": "Farooq – Import Export, Mumbai",
        "turns": [
            "hello",
            "I do import export business, tracking shipments documents and payments across different countries is very complex",
            "I want to see status of each shipment in one place"
        ]
    },
    {
        "name": "Linga – Textile Shop, Gadag",
        "turns": [
            "hi",
            "saree and cloth shop, I have stock of thousands of items, when customer asks for a specific design I dont know if I have it",
            "how much for just inventory with search"
        ]
    }
]


def chat(message, history):
    data = json.dumps({"message": message, "history": history}).encode("utf-8")
    req = urllib.request.Request(
        BASE_URL,
        data=data,
        headers={"Content-Type": "application/json"},
        method="POST"
    )
    try:
        with urllib.request.urlopen(req, timeout=15) as resp:
            result = json.loads(resp.read().decode())
            return result.get("reply", "")
    except Exception as e:
        return f"[ERROR: {e}]"


def run_conversation(biz):
    print(f"\n{'='*60}")
    print(f"  {biz['name']}")
    print(f"{'='*60}")
    history = []
    for turn_msg in biz["turns"]:
        reply = chat(turn_msg, history)
        print(f"\n  [{biz['name'].split('–')[0].strip()}]: {turn_msg}")
        print(f"  [Bot]: {reply[:120]}{'...' if len(reply) > 120 else ''}")
        history.append({"role": "user",  "content": turn_msg})
        history.append({"role": "bot",   "content": reply})
        time.sleep(0.3)


print(f"\nSeeding chatbot with {len(BUSINESSMEN)} businessman conversations...\n")

for i, biz in enumerate(BUSINESSMEN, 1):
    print(f"[{i}/{len(BUSINESSMEN)}] Running: {biz['name']}", end="", flush=True)
    run_conversation(biz)
    time.sleep(0.2)

print(f"\n\n{'='*60}")
print(f"  Done! {len(BUSINESSMEN)} conversations seeded into memory.")
print(f"  Memory file: wwwroot/semantic_memory.json")
print(f"{'='*60}\n")
