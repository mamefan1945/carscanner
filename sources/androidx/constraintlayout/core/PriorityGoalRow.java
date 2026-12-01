package androidx.constraintlayout.core;

import defpackage.g9;
import defpackage.qf;
import defpackage.u6;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PriorityGoalRow extends ArrayRow {
    public SolverVariable[] e;
    public SolverVariable[] f;
    public int g;
    public final g9 h;

    public PriorityGoalRow(Cache cache) {
        super(cache);
        this.e = new SolverVariable[128];
        this.f = new SolverVariable[128];
        this.g = 0;
        this.h = new g9(this);
    }

    @Override // androidx.constraintlayout.core.ArrayRow
    public final void addError(SolverVariable solverVariable) {
        this.h.b = solverVariable;
        Arrays.fill(solverVariable.d, qf.HUE_RED);
        solverVariable.d[solverVariable.strength] = 1.0f;
        d(solverVariable);
    }

    @Override // androidx.constraintlayout.core.ArrayRow
    public final void clear() {
        this.g = 0;
        this.b = qf.HUE_RED;
    }

    public final void d(SolverVariable solverVariable) {
        int i;
        SolverVariable[] solverVariableArr;
        int i2 = this.g + 1;
        SolverVariable[] solverVariableArr2 = this.e;
        if (i2 > solverVariableArr2.length) {
            SolverVariable[] solverVariableArr3 = (SolverVariable[]) Arrays.copyOf(solverVariableArr2, solverVariableArr2.length * 2);
            this.e = solverVariableArr3;
            this.f = (SolverVariable[]) Arrays.copyOf(solverVariableArr3, solverVariableArr3.length * 2);
        }
        SolverVariable[] solverVariableArr4 = this.e;
        int i3 = this.g;
        solverVariableArr4[i3] = solverVariable;
        int i4 = i3 + 1;
        this.g = i4;
        if (i4 > 1 && solverVariableArr4[i3].id > solverVariable.id) {
            int i5 = 0;
            while (true) {
                i = this.g;
                solverVariableArr = this.f;
                if (i5 >= i) {
                    break;
                }
                solverVariableArr[i5] = this.e[i5];
                i5++;
            }
            Arrays.sort(solverVariableArr, 0, i, new u6((byte) 5));
            for (int i6 = 0; i6 < this.g; i6++) {
                this.e[i6] = this.f[i6];
            }
        }
        solverVariable.inGoal = true;
        solverVariable.addToRow(this);
    }

    public final void e(SolverVariable solverVariable) {
        int i = 0;
        while (i < this.g) {
            if (this.e[i] == solverVariable) {
                while (true) {
                    int i2 = this.g;
                    if (i >= i2 - 1) {
                        this.g = i2 - 1;
                        solverVariable.inGoal = false;
                        return;
                    } else {
                        SolverVariable[] solverVariableArr = this.e;
                        int i3 = i + 1;
                        solverVariableArr[i] = solverVariableArr[i3];
                        i = i3;
                    }
                }
            } else {
                i++;
            }
        }
    }

    @Override // androidx.constraintlayout.core.ArrayRow, defpackage.hs0
    public final SolverVariable getPivotCandidate(LinearSystem linearSystem, boolean[] zArr) {
        int i = -1;
        for (int i2 = 0; i2 < this.g; i2++) {
            SolverVariable[] solverVariableArr = this.e;
            SolverVariable solverVariable = solverVariableArr[i2];
            if (!zArr[solverVariable.id]) {
                g9 g9Var = this.h;
                g9Var.b = solverVariable;
                int i3 = 8;
                if (i != -1) {
                    SolverVariable solverVariable2 = solverVariableArr[i];
                    while (i3 >= 0) {
                        float f = solverVariable2.d[i3];
                        float f2 = ((SolverVariable) g9Var.b).d[i3];
                        if (f2 != f) {
                            if (f2 >= f) {
                                break;
                            }
                            i = i2;
                            break;
                            break;
                        }
                        i3--;
                    }
                } else {
                    while (i3 >= 0) {
                        float f3 = ((SolverVariable) g9Var.b).d[i3];
                        if (f3 > qf.HUE_RED) {
                            break;
                        }
                        if (f3 < qf.HUE_RED) {
                            i = i2;
                            break;
                        }
                        i3--;
                    }
                }
            }
        }
        if (i == -1) {
            return null;
        }
        return this.e[i];
    }

    @Override // androidx.constraintlayout.core.ArrayRow
    public final boolean isEmpty() {
        return this.g == 0;
    }

    @Override // androidx.constraintlayout.core.ArrayRow
    public final String toString() {
        String str = " goal -> (" + this.b + ") : ";
        for (int i = 0; i < this.g; i++) {
            SolverVariable solverVariable = this.e[i];
            g9 g9Var = this.h;
            g9Var.b = solverVariable;
            str = str + g9Var + " ";
        }
        return str;
    }

    @Override // androidx.constraintlayout.core.ArrayRow
    public final void updateFromRow(LinearSystem linearSystem, ArrayRow arrayRow, boolean z) {
        SolverVariable solverVariable = arrayRow.a;
        if (solverVariable == null) {
            return;
        }
        float[] fArr = solverVariable.d;
        ArrayRow.ArrayRowVariables arrayRowVariables = arrayRow.variables;
        int currentSize = arrayRowVariables.getCurrentSize();
        for (int i = 0; i < currentSize; i++) {
            SolverVariable variable = arrayRowVariables.getVariable(i);
            float variableValue = arrayRowVariables.getVariableValue(i);
            g9 g9Var = this.h;
            g9Var.b = variable;
            if (variable.inGoal) {
                boolean z2 = true;
                for (int i2 = 0; i2 < 9; i2++) {
                    float[] fArr2 = ((SolverVariable) g9Var.b).d;
                    float f = (fArr[i2] * variableValue) + fArr2[i2];
                    fArr2[i2] = f;
                    if (Math.abs(f) < 1.0E-4f) {
                        ((SolverVariable) g9Var.b).d[i2] = 0.0f;
                    } else {
                        z2 = false;
                    }
                }
                if (z2) {
                    ((PriorityGoalRow) g9Var.c).e((SolverVariable) g9Var.b);
                }
            } else {
                for (int i3 = 0; i3 < 9; i3++) {
                    float f2 = fArr[i3];
                    if (f2 != qf.HUE_RED) {
                        float f3 = f2 * variableValue;
                        if (Math.abs(f3) < 1.0E-4f) {
                            f3 = 0.0f;
                        }
                        ((SolverVariable) g9Var.b).d[i3] = f3;
                    } else {
                        ((SolverVariable) g9Var.b).d[i3] = 0.0f;
                    }
                }
                d(variable);
            }
            this.b = (arrayRow.b * variableValue) + this.b;
        }
        e(solverVariable);
    }
}
