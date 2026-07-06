import { useState } from 'react';
import './App.css';

function App() {
    const [annualSalary, setAnnualSalary] = useState();
    const [taxToPay, setSetTaxToPay] = useState(0);

    return (
        <div>
            <div>
                <h3>Personal Tax Return</h3>
                <p>Please enter your annual salary to calculate the tax to be paid.</p>
                <input placeholder='Annual Salary' type='number' value={annualSalary} onChange={e => setAnnualSalary(e.target.value)} />
                <button onClick={() => onCalculateTax(annualSalary)}>Calculate Tax</button>
            </div>
            <div>
                <label>Tax to pay: </label>
                <input value={taxToPay} readOnly={true} />
            </div>
        </div>
    );

    // Click handler for the Calculate Tax button
    function onCalculateTax(annualSalary) {
        const getTax = async () => { getTaxToPay(annualSalary); }

        getTax();
    }

    // Retrieve the tax to be paid
    async function getTaxToPay(annualSalary) {

        const response = await fetch('tax',
            {
                method: 'POST',
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ annualSalary: annualSalary })
            });
        if (response.ok) {
            const data = await response.json();
            setSetTaxToPay(data);
        }
    }
}

export default App;