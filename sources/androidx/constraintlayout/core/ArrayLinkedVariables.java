package androidx.constraintlayout.core;

import defpackage.qf;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ArrayLinkedVariables implements ArrayRow.ArrayRowVariables {
    public final ArrayRow b;
    protected final Cache mCache;
    public int a = 0;
    public int c = 8;
    public int[] d = new int[8];
    public int[] e = new int[8];
    public float[] f = new float[8];
    public int g = -1;
    public int h = -1;
    public boolean i = false;

    public ArrayLinkedVariables(ArrayRow arrayRow, Cache cache) {
        this.b = arrayRow;
        this.mCache = cache;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public void add(SolverVariable solverVariable, float f, boolean z) {
        int[] iArr;
        if (f <= -0.001f || f >= 0.001f) {
            int i = this.g;
            ArrayRow arrayRow = this.b;
            if (i == -1) {
                this.g = 0;
                this.f[0] = f;
                this.d[0] = solverVariable.id;
                this.e[0] = -1;
                solverVariable.usageInRowCount++;
                solverVariable.addToRow(arrayRow);
                this.a++;
                if (this.i) {
                    return;
                }
                int i2 = this.h + 1;
                this.h = i2;
                int[] iArr2 = this.d;
                if (i2 >= iArr2.length) {
                    this.i = true;
                    this.h = iArr2.length - 1;
                    return;
                }
                return;
            }
            int i3 = -1;
            for (int i4 = 0; i != -1 && i4 < this.a; i4++) {
                int i5 = this.d[i];
                int i6 = solverVariable.id;
                if (i5 == i6) {
                    float[] fArr = this.f;
                    float f2 = fArr[i] + f;
                    if (f2 > -0.001f && f2 < 0.001f) {
                        f2 = 0.0f;
                    }
                    fArr[i] = f2;
                    if (f2 == qf.HUE_RED) {
                        int i7 = this.g;
                        int[] iArr3 = this.e;
                        if (i == i7) {
                            this.g = iArr3[i];
                        } else {
                            iArr3[i3] = iArr3[i];
                        }
                        if (z) {
                            solverVariable.removeFromRow(arrayRow);
                        }
                        if (this.i) {
                            this.h = i;
                        }
                        solverVariable.usageInRowCount--;
                        this.a--;
                        return;
                    }
                    return;
                }
                if (i5 < i6) {
                    i3 = i;
                }
                i = this.e[i];
            }
            int length = this.h;
            int i8 = length + 1;
            if (this.i) {
                int[] iArr4 = this.d;
                if (iArr4[length] != -1) {
                    length = iArr4.length;
                }
            } else {
                length = i8;
            }
            int[] iArr5 = this.d;
            if (length < iArr5.length || this.a >= iArr5.length) {
                iArr = iArr5;
                break;
            }
            int i9 = 0;
            while (true) {
                iArr = this.d;
                if (i9 >= iArr.length) {
                    iArr5 = iArr;
                    iArr = iArr5;
                    break;
                } else {
                    if (iArr[i9] == -1) {
                        length = i9;
                        break;
                    }
                    i9++;
                }
            }
            if (length >= iArr.length) {
                length = iArr.length;
                int i10 = this.c * 2;
                this.c = i10;
                this.i = false;
                this.h = length - 1;
                this.f = Arrays.copyOf(this.f, i10);
                this.d = Arrays.copyOf(this.d, this.c);
                this.e = Arrays.copyOf(this.e, this.c);
            }
            this.d[length] = solverVariable.id;
            this.f[length] = f;
            int[] iArr6 = this.e;
            if (i3 != -1) {
                iArr6[length] = iArr6[i3];
                iArr6[i3] = length;
            } else {
                iArr6[length] = this.g;
                this.g = length;
            }
            solverVariable.usageInRowCount++;
            solverVariable.addToRow(arrayRow);
            this.a++;
            if (!this.i) {
                this.h++;
            }
            int i11 = this.h;
            int[] iArr7 = this.d;
            if (i11 >= iArr7.length) {
                this.i = true;
                this.h = iArr7.length - 1;
            }
        }
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public final void clear() {
        int i = this.g;
        for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
            SolverVariable solverVariable = this.mCache.d[this.d[i]];
            if (solverVariable != null) {
                solverVariable.removeFromRow(this.b);
            }
            i = this.e[i];
        }
        this.g = -1;
        this.h = -1;
        this.i = false;
        this.a = 0;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public boolean contains(SolverVariable solverVariable) {
        int i = this.g;
        if (i != -1) {
            for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
                if (this.d[i] == solverVariable.id) {
                    return true;
                }
                i = this.e[i];
            }
        }
        return false;
    }

    public void display() {
        int i = this.a;
        System.out.print("{ ");
        for (int i2 = 0; i2 < i; i2++) {
            SolverVariable variable = getVariable(i2);
            if (variable != null) {
                System.out.print(variable + " = " + getVariableValue(i2) + " ");
            }
        }
        System.out.println(" }");
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public void divideByAmount(float f) {
        int i = this.g;
        for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
            float[] fArr = this.f;
            fArr[i] = fArr[i] / f;
            i = this.e[i];
        }
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public final float get(SolverVariable solverVariable) {
        int i = this.g;
        for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
            if (this.d[i] == solverVariable.id) {
                return this.f[i];
            }
            i = this.e[i];
        }
        return qf.HUE_RED;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public int getCurrentSize() {
        return this.a;
    }

    public int getHead() {
        return this.g;
    }

    public final int getId(int i) {
        return this.d[i];
    }

    public final int getNextIndice(int i) {
        return this.e[i];
    }

    public final float getValue(int i) {
        return this.f[i];
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public SolverVariable getVariable(int i) {
        int i2 = this.g;
        for (int i3 = 0; i2 != -1 && i3 < this.a; i3++) {
            if (i3 == i) {
                return this.mCache.d[this.d[i2]];
            }
            i2 = this.e[i2];
        }
        return null;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public float getVariableValue(int i) {
        int i2 = this.g;
        for (int i3 = 0; i2 != -1 && i3 < this.a; i3++) {
            if (i3 == i) {
                return this.f[i2];
            }
            i2 = this.e[i2];
        }
        return qf.HUE_RED;
    }

    public int indexOf(SolverVariable solverVariable) {
        int i = this.g;
        if (i != -1) {
            for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
                if (this.d[i] == solverVariable.id) {
                    return i;
                }
                i = this.e[i];
            }
        }
        return -1;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public void invert() {
        int i = this.g;
        for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
            float[] fArr = this.f;
            fArr[i] = fArr[i] * (-1.0f);
            i = this.e[i];
        }
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public final void put(SolverVariable solverVariable, float f) {
        int[] iArr;
        if (f == qf.HUE_RED) {
            remove(solverVariable, true);
            return;
        }
        int i = this.g;
        ArrayRow arrayRow = this.b;
        if (i == -1) {
            this.g = 0;
            this.f[0] = f;
            this.d[0] = solverVariable.id;
            this.e[0] = -1;
            solverVariable.usageInRowCount++;
            solverVariable.addToRow(arrayRow);
            this.a++;
            if (this.i) {
                return;
            }
            int i2 = this.h + 1;
            this.h = i2;
            int[] iArr2 = this.d;
            if (i2 >= iArr2.length) {
                this.i = true;
                this.h = iArr2.length - 1;
                return;
            }
            return;
        }
        int i3 = -1;
        for (int i4 = 0; i != -1 && i4 < this.a; i4++) {
            int i5 = this.d[i];
            int i6 = solverVariable.id;
            if (i5 == i6) {
                this.f[i] = f;
                return;
            }
            if (i5 < i6) {
                i3 = i;
            }
            i = this.e[i];
        }
        int length = this.h;
        int i7 = length + 1;
        if (this.i) {
            int[] iArr3 = this.d;
            if (iArr3[length] != -1) {
                length = iArr3.length;
            }
        } else {
            length = i7;
        }
        int[] iArr4 = this.d;
        if (length < iArr4.length || this.a >= iArr4.length) {
            iArr = iArr4;
            break;
        }
        int i8 = 0;
        while (true) {
            iArr = this.d;
            if (i8 >= iArr.length) {
                iArr4 = iArr;
                iArr = iArr4;
                break;
            } else {
                if (iArr[i8] == -1) {
                    length = i8;
                    break;
                }
                i8++;
            }
        }
        if (length >= iArr.length) {
            length = iArr.length;
            int i9 = this.c * 2;
            this.c = i9;
            this.i = false;
            this.h = length - 1;
            this.f = Arrays.copyOf(this.f, i9);
            this.d = Arrays.copyOf(this.d, this.c);
            this.e = Arrays.copyOf(this.e, this.c);
        }
        this.d[length] = solverVariable.id;
        this.f[length] = f;
        int[] iArr5 = this.e;
        if (i3 != -1) {
            iArr5[length] = iArr5[i3];
            iArr5[i3] = length;
        } else {
            iArr5[length] = this.g;
            this.g = length;
        }
        solverVariable.usageInRowCount++;
        solverVariable.addToRow(arrayRow);
        int i10 = this.a + 1;
        this.a = i10;
        if (!this.i) {
            this.h++;
        }
        int[] iArr6 = this.d;
        if (i10 >= iArr6.length) {
            this.i = true;
        }
        if (this.h >= iArr6.length) {
            this.i = true;
            this.h = iArr6.length - 1;
        }
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public final float remove(SolverVariable solverVariable, boolean z) {
        int i = this.g;
        if (i == -1) {
            return qf.HUE_RED;
        }
        int i2 = 0;
        int i3 = -1;
        while (i != -1 && i2 < this.a) {
            if (this.d[i] == solverVariable.id) {
                int i4 = this.g;
                int[] iArr = this.e;
                if (i == i4) {
                    this.g = iArr[i];
                } else {
                    iArr[i3] = iArr[i];
                }
                if (z) {
                    solverVariable.removeFromRow(this.b);
                }
                solverVariable.usageInRowCount--;
                this.a--;
                this.d[i] = -1;
                if (this.i) {
                    this.h = i;
                }
                return this.f[i];
            }
            i2++;
            i3 = i;
            i = this.e[i];
        }
        return qf.HUE_RED;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public int sizeInBytes() {
        return (this.d.length * 12) + 36;
    }

    public final String toString() {
        int i = this.g;
        String string = "";
        for (int i2 = 0; i != -1 && i2 < this.a; i2++) {
            StringBuilder sb = new StringBuilder(string.concat(" -> ") + this.f[i] + " : ");
            sb.append(this.mCache.d[this.d[i]]);
            string = sb.toString();
            i = this.e[i];
        }
        return string;
    }

    @Override // androidx.constraintlayout.core.ArrayRow.ArrayRowVariables
    public float use(ArrayRow arrayRow, boolean z) {
        float f = get(arrayRow.a);
        remove(arrayRow.a, z);
        ArrayRow.ArrayRowVariables arrayRowVariables = arrayRow.variables;
        int currentSize = arrayRowVariables.getCurrentSize();
        for (int i = 0; i < currentSize; i++) {
            SolverVariable variable = arrayRowVariables.getVariable(i);
            add(variable, arrayRowVariables.get(variable) * f, z);
        }
        return f;
    }
}
