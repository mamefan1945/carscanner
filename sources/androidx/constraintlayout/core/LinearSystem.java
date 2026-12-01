package androidx.constraintlayout.core;

import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import defpackage.b2;
import defpackage.gc1;
import defpackage.hs0;
import defpackage.qf;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LinearSystem {
    public static long ARRAY_ROW_CREATION = 0;
    public static final boolean DEBUG = false;
    public static final boolean FULL_DEBUG = false;
    public static long OPTIMIZED_ARRAY_ROW_CREATION = 0;
    public static boolean OPTIMIZED_ENGINE = false;
    public static boolean SIMPLIFY_SYNONYMS = true;
    public static boolean SKIP_COLUMNS = true;
    public static boolean USE_BASIC_SYNONYMS = true;
    public static boolean USE_DEPENDENCY_ORDERING = false;
    public static boolean USE_SYNONYMS = true;
    public static Metrics sMetrics;
    public final PriorityGoalRow c;
    public final Cache k;
    public ArrayRow n;
    public int a = 1000;
    public boolean hasSimpleDefinition = false;
    public int b = 0;
    public int d = 32;
    public int e = 32;
    public boolean graphOptimizer = false;
    public boolean newgraphOptimizer = false;
    public boolean[] g = new boolean[32];
    public int h = 1;
    public int i = 0;
    public int j = 32;
    public SolverVariable[] l = new SolverVariable[1000];
    public int m = 0;
    public ArrayRow[] f = new ArrayRow[32];

    public LinearSystem() {
        h();
        Cache cache = new Cache();
        this.k = cache;
        this.c = new PriorityGoalRow(cache);
        if (OPTIMIZED_ENGINE) {
            this.n = new a(cache);
        } else {
            this.n = new ArrayRow(cache);
        }
    }

    public static ArrayRow createRowDimensionPercent(LinearSystem linearSystem, SolverVariable solverVariable, SolverVariable solverVariable2, float f) {
        ArrayRow arrayRowCreateRow = linearSystem.createRow();
        arrayRowCreateRow.variables.put(solverVariable, -1.0f);
        arrayRowCreateRow.variables.put(solverVariable2, f);
        return arrayRowCreateRow;
    }

    public static Metrics getMetrics() {
        return sMetrics;
    }

    public final SolverVariable a(SolverVariable.Type type, String str) {
        SolverVariable solverVariable = (SolverVariable) this.k.c.b();
        if (solverVariable == null) {
            solverVariable = new SolverVariable(type, str);
            solverVariable.setType(type, str);
        } else {
            solverVariable.reset();
            solverVariable.setType(type, str);
        }
        int i = this.m;
        int i2 = this.a;
        if (i >= i2) {
            int i3 = i2 * 2;
            this.a = i3;
            this.l = (SolverVariable[]) Arrays.copyOf(this.l, i3);
        }
        SolverVariable[] solverVariableArr = this.l;
        int i4 = this.m;
        this.m = i4 + 1;
        solverVariableArr[i4] = solverVariable;
        return solverVariable;
    }

    public void addCenterPoint(ConstraintWidget constraintWidget, ConstraintWidget constraintWidget2, float f, int i) {
        ConstraintAnchor.Type type = ConstraintAnchor.Type.LEFT;
        SolverVariable solverVariableCreateObjectVariable = createObjectVariable(constraintWidget.getAnchor(type));
        ConstraintAnchor.Type type2 = ConstraintAnchor.Type.TOP;
        SolverVariable solverVariableCreateObjectVariable2 = createObjectVariable(constraintWidget.getAnchor(type2));
        ConstraintAnchor.Type type3 = ConstraintAnchor.Type.RIGHT;
        SolverVariable solverVariableCreateObjectVariable3 = createObjectVariable(constraintWidget.getAnchor(type3));
        ConstraintAnchor.Type type4 = ConstraintAnchor.Type.BOTTOM;
        SolverVariable solverVariableCreateObjectVariable4 = createObjectVariable(constraintWidget.getAnchor(type4));
        SolverVariable solverVariableCreateObjectVariable5 = createObjectVariable(constraintWidget2.getAnchor(type));
        SolverVariable solverVariableCreateObjectVariable6 = createObjectVariable(constraintWidget2.getAnchor(type2));
        SolverVariable solverVariableCreateObjectVariable7 = createObjectVariable(constraintWidget2.getAnchor(type3));
        SolverVariable solverVariableCreateObjectVariable8 = createObjectVariable(constraintWidget2.getAnchor(type4));
        ArrayRow arrayRowCreateRow = createRow();
        double d = f;
        double d2 = i;
        arrayRowCreateRow.createRowWithAngle(solverVariableCreateObjectVariable2, solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable6, solverVariableCreateObjectVariable8, (float) (Math.sin(d) * d2));
        addConstraint(arrayRowCreateRow);
        ArrayRow arrayRowCreateRow2 = createRow();
        arrayRowCreateRow2.createRowWithAngle(solverVariableCreateObjectVariable, solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, solverVariableCreateObjectVariable7, (float) (Math.cos(d) * d2));
        addConstraint(arrayRowCreateRow2);
    }

    public void addCentering(SolverVariable solverVariable, SolverVariable solverVariable2, int i, float f, SolverVariable solverVariable3, SolverVariable solverVariable4, int i2, int i3) {
        ArrayRow arrayRowCreateRow = createRow();
        if (solverVariable2 == solverVariable3) {
            arrayRowCreateRow.variables.put(solverVariable, 1.0f);
            arrayRowCreateRow.variables.put(solverVariable4, 1.0f);
            arrayRowCreateRow.variables.put(solverVariable2, -2.0f);
        } else if (f == 0.5f) {
            arrayRowCreateRow.variables.put(solverVariable, 1.0f);
            arrayRowCreateRow.variables.put(solverVariable2, -1.0f);
            arrayRowCreateRow.variables.put(solverVariable3, -1.0f);
            arrayRowCreateRow.variables.put(solverVariable4, 1.0f);
            if (i > 0 || i2 > 0) {
                arrayRowCreateRow.b = (-i) + i2;
            }
        } else if (f <= qf.HUE_RED) {
            arrayRowCreateRow.variables.put(solverVariable, -1.0f);
            arrayRowCreateRow.variables.put(solverVariable2, 1.0f);
            arrayRowCreateRow.b = i;
        } else {
            ArrayRow.ArrayRowVariables arrayRowVariables = arrayRowCreateRow.variables;
            if (f >= 1.0f) {
                arrayRowVariables.put(solverVariable4, -1.0f);
                arrayRowCreateRow.variables.put(solverVariable3, 1.0f);
                arrayRowCreateRow.b = -i2;
            } else {
                float f2 = 1.0f - f;
                arrayRowVariables.put(solverVariable, f2 * 1.0f);
                arrayRowCreateRow.variables.put(solverVariable2, f2 * (-1.0f));
                arrayRowCreateRow.variables.put(solverVariable3, (-1.0f) * f);
                arrayRowCreateRow.variables.put(solverVariable4, 1.0f * f);
                if (i > 0 || i2 > 0) {
                    arrayRowCreateRow.b = (i2 * f) + ((-i) * f2);
                }
            }
        }
        if (i3 != 8) {
            arrayRowCreateRow.addError(this, i3);
        }
        addConstraint(arrayRowCreateRow);
    }

    /* JADX WARN: Code duplicated, block: B:30:0x007a  */
    /* JADX WARN: Code duplicated, block: B:31:0x007c  */
    /* JADX WARN: Code duplicated, block: B:48:0x009f  */
    /* JADX WARN: Code duplicated, block: B:49:0x00a1  */
    /* JADX WARN: Code duplicated, block: B:96:0x0151  */
    public void addConstraint(ArrayRow arrayRow) {
        boolean z;
        boolean z2;
        SolverVariable solverVariablePickPivot;
        if (arrayRow == null) {
            return;
        }
        Metrics metrics = sMetrics;
        long j = 1;
        if (metrics != null) {
            metrics.constraints++;
            if (arrayRow.d) {
                metrics.simpleconstraints++;
            }
        }
        boolean z3 = true;
        if (this.i + 1 >= this.j || this.h + 1 >= this.e) {
            e();
        }
        if (arrayRow.d) {
            z = false;
        } else {
            arrayRow.updateFromSystem(this);
            if (arrayRow.isEmpty()) {
                return;
            }
            float f = arrayRow.b;
            float f2 = qf.HUE_RED;
            if (f < qf.HUE_RED) {
                arrayRow.b = f * (-1.0f);
                arrayRow.variables.invert();
            }
            int currentSize = arrayRow.variables.getCurrentSize();
            float f3 = 0.0f;
            float f4 = 0.0f;
            SolverVariable solverVariable = null;
            SolverVariable solverVariable2 = null;
            int i = 0;
            boolean z4 = false;
            boolean z5 = false;
            while (i < currentSize) {
                long j2 = j;
                float variableValue = arrayRow.variables.getVariableValue(i);
                SolverVariable variable = arrayRow.variables.getVariable(i);
                float f5 = f2;
                if (variable.e == SolverVariable.Type.UNRESTRICTED) {
                    if (solverVariable == null) {
                        if (variable.usageInRowCount <= 1) {
                            z4 = true;
                        } else {
                            z4 = false;
                        }
                        f3 = variableValue;
                        solverVariable = variable;
                    } else if (f3 > variableValue) {
                        if (variable.usageInRowCount <= 1) {
                            z4 = true;
                        } else {
                            z4 = false;
                        }
                        f3 = variableValue;
                        solverVariable = variable;
                    } else if (!z4 && variable.usageInRowCount <= 1) {
                        f3 = variableValue;
                        solverVariable = variable;
                        z4 = true;
                    }
                } else if (solverVariable == null && variableValue < f5) {
                    if (solverVariable2 == null) {
                        if (variable.usageInRowCount <= 1) {
                            z5 = true;
                        } else {
                            z5 = false;
                        }
                        f4 = variableValue;
                        solverVariable2 = variable;
                    } else if (f4 > variableValue) {
                        if (variable.usageInRowCount <= 1) {
                            z5 = true;
                        } else {
                            z5 = false;
                        }
                        f4 = variableValue;
                        solverVariable2 = variable;
                    } else if (!z5 && variable.usageInRowCount <= 1) {
                        f4 = variableValue;
                        solverVariable2 = variable;
                        z5 = true;
                    }
                }
                i++;
                j = j2;
                f2 = f5;
            }
            long j3 = j;
            float f6 = f2;
            if (solverVariable == null) {
                solverVariable = solverVariable2;
            }
            if (solverVariable == null) {
                z2 = true;
            } else {
                arrayRow.b(solverVariable);
                z2 = false;
            }
            if (arrayRow.variables.getCurrentSize() == 0) {
                arrayRow.d = true;
            }
            if (z2) {
                SolverVariable solverVariableCreateExtraVariable = createExtraVariable();
                arrayRow.a = solverVariableCreateExtraVariable;
                int i2 = this.i;
                b(arrayRow);
                if (this.i == i2 + 1) {
                    ArrayRow arrayRow2 = this.n;
                    arrayRow2.a = null;
                    arrayRow2.variables.clear();
                    for (int i3 = 0; i3 < arrayRow.variables.getCurrentSize(); i3++) {
                        arrayRow2.variables.add(arrayRow.variables.getVariable(i3), arrayRow.variables.getVariableValue(i3), true);
                    }
                    g(this.n);
                    if (solverVariableCreateExtraVariable.b == -1) {
                        if (arrayRow.a == solverVariableCreateExtraVariable && (solverVariablePickPivot = arrayRow.pickPivot(solverVariableCreateExtraVariable)) != null) {
                            Metrics metrics2 = sMetrics;
                            if (metrics2 != null) {
                                metrics2.pivots += j3;
                            }
                            arrayRow.b(solverVariablePickPivot);
                        }
                        if (!arrayRow.d) {
                            arrayRow.a.updateReferencesWithNewDefinition(this, arrayRow);
                        }
                        boolean z6 = OPTIMIZED_ENGINE;
                        Cache cache = this.k;
                        if (z6) {
                            cache.a.c(arrayRow);
                        } else {
                            cache.b.c(arrayRow);
                        }
                        this.i--;
                    }
                } else {
                    z3 = false;
                }
            } else {
                z3 = false;
            }
            SolverVariable solverVariable3 = arrayRow.a;
            if (solverVariable3 == null) {
                return;
            }
            if (solverVariable3.e != SolverVariable.Type.UNRESTRICTED && arrayRow.b < f6) {
                return;
            } else {
                z = z3;
            }
        }
        if (z) {
            return;
        }
        b(arrayRow);
    }

    public void addEquality(SolverVariable solverVariable, int i) {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.mSimpleEquations++;
        }
        if (USE_BASIC_SYNONYMS && solverVariable.b == -1) {
            float f = i;
            solverVariable.setFinalValue(this, f);
            for (int i2 = 0; i2 < this.b + 1; i2++) {
                SolverVariable solverVariable2 = this.k.d[i2];
                if (solverVariable2 != null && solverVariable2.h && solverVariable2.i == solverVariable.id) {
                    solverVariable2.setFinalValue(this, solverVariable2.j + f);
                }
            }
            return;
        }
        int i3 = solverVariable.b;
        if (i3 == -1) {
            ArrayRow arrayRowCreateRow = createRow();
            arrayRowCreateRow.a = solverVariable;
            float f2 = i;
            solverVariable.computedValue = f2;
            arrayRowCreateRow.b = f2;
            arrayRowCreateRow.d = true;
            addConstraint(arrayRowCreateRow);
            return;
        }
        ArrayRow arrayRow = this.f[i3];
        if (arrayRow.d) {
            arrayRow.b = i;
            return;
        }
        if (arrayRow.variables.getCurrentSize() == 0) {
            arrayRow.d = true;
            arrayRow.b = i;
        } else {
            ArrayRow arrayRowCreateRow2 = createRow();
            arrayRowCreateRow2.createRowEquals(solverVariable, i);
            addConstraint(arrayRowCreateRow2);
        }
    }

    public void addGreaterBarrier(SolverVariable solverVariable, SolverVariable solverVariable2, int i, boolean z) {
        ArrayRow arrayRowCreateRow = createRow();
        SolverVariable solverVariableCreateSlackVariable = createSlackVariable();
        solverVariableCreateSlackVariable.strength = 0;
        arrayRowCreateRow.createRowGreaterThan(solverVariable, solverVariable2, solverVariableCreateSlackVariable, i);
        addConstraint(arrayRowCreateRow);
    }

    public void addGreaterThan(SolverVariable solverVariable, SolverVariable solverVariable2, int i, int i2) {
        ArrayRow arrayRowCreateRow = createRow();
        SolverVariable solverVariableCreateSlackVariable = createSlackVariable();
        solverVariableCreateSlackVariable.strength = 0;
        arrayRowCreateRow.createRowGreaterThan(solverVariable, solverVariable2, solverVariableCreateSlackVariable, i);
        if (i2 != 8) {
            arrayRowCreateRow.variables.put(createErrorVariable(i2, null), (int) (arrayRowCreateRow.variables.get(solverVariableCreateSlackVariable) * (-1.0f)));
        }
        addConstraint(arrayRowCreateRow);
    }

    public void addLowerBarrier(SolverVariable solverVariable, SolverVariable solverVariable2, int i, boolean z) {
        ArrayRow arrayRowCreateRow = createRow();
        SolverVariable solverVariableCreateSlackVariable = createSlackVariable();
        solverVariableCreateSlackVariable.strength = 0;
        arrayRowCreateRow.createRowLowerThan(solverVariable, solverVariable2, solverVariableCreateSlackVariable, i);
        addConstraint(arrayRowCreateRow);
    }

    public void addLowerThan(SolverVariable solverVariable, SolverVariable solverVariable2, int i, int i2) {
        ArrayRow arrayRowCreateRow = createRow();
        SolverVariable solverVariableCreateSlackVariable = createSlackVariable();
        solverVariableCreateSlackVariable.strength = 0;
        arrayRowCreateRow.createRowLowerThan(solverVariable, solverVariable2, solverVariableCreateSlackVariable, i);
        if (i2 != 8) {
            arrayRowCreateRow.variables.put(createErrorVariable(i2, null), (int) (arrayRowCreateRow.variables.get(solverVariableCreateSlackVariable) * (-1.0f)));
        }
        addConstraint(arrayRowCreateRow);
    }

    public void addRatio(SolverVariable solverVariable, SolverVariable solverVariable2, SolverVariable solverVariable3, SolverVariable solverVariable4, float f, int i) {
        ArrayRow arrayRowCreateRow = createRow();
        arrayRowCreateRow.createRowDimensionRatio(solverVariable, solverVariable2, solverVariable3, solverVariable4, f);
        if (i != 8) {
            arrayRowCreateRow.addError(this, i);
        }
        addConstraint(arrayRowCreateRow);
    }

    public void addSynonym(SolverVariable solverVariable, SolverVariable solverVariable2, int i) {
        if (solverVariable.b != -1 || i != 0) {
            addEquality(solverVariable, solverVariable2, i, 8);
            return;
        }
        boolean z = solverVariable2.h;
        Cache cache = this.k;
        if (z) {
            solverVariable2 = cache.d[solverVariable2.i];
        }
        if (solverVariable.h) {
            SolverVariable solverVariable3 = cache.d[solverVariable.i];
        } else {
            solverVariable.setSynonym(this, solverVariable2, qf.HUE_RED);
        }
    }

    public final void b(ArrayRow arrayRow) {
        int i;
        if (SIMPLIFY_SYNONYMS && arrayRow.d) {
            arrayRow.a.setFinalValue(this, arrayRow.b);
        } else {
            ArrayRow[] arrayRowArr = this.f;
            int i2 = this.i;
            arrayRowArr[i2] = arrayRow;
            SolverVariable solverVariable = arrayRow.a;
            solverVariable.b = i2;
            this.i = i2 + 1;
            solverVariable.updateReferencesWithNewDefinition(this, arrayRow);
        }
        if (SIMPLIFY_SYNONYMS && this.hasSimpleDefinition) {
            int i3 = 0;
            while (i3 < this.i) {
                if (this.f[i3] == null) {
                    System.out.println("WTF");
                }
                ArrayRow arrayRow2 = this.f[i3];
                if (arrayRow2 != null && arrayRow2.d) {
                    arrayRow2.a.setFinalValue(this, arrayRow2.b);
                    boolean z = OPTIMIZED_ENGINE;
                    Cache cache = this.k;
                    if (z) {
                        cache.a.c(arrayRow2);
                    } else {
                        cache.b.c(arrayRow2);
                    }
                    this.f[i3] = null;
                    int i4 = i3 + 1;
                    int i5 = i4;
                    while (true) {
                        i = this.i;
                        if (i4 >= i) {
                            break;
                        }
                        ArrayRow[] arrayRowArr2 = this.f;
                        int i6 = i4 - 1;
                        ArrayRow arrayRow3 = arrayRowArr2[i4];
                        arrayRowArr2[i6] = arrayRow3;
                        SolverVariable solverVariable2 = arrayRow3.a;
                        if (solverVariable2.b == i4) {
                            solverVariable2.b = i6;
                        }
                        i5 = i4;
                        i4++;
                    }
                    if (i5 < i) {
                        this.f[i5] = null;
                    }
                    this.i = i - 1;
                    i3--;
                }
                i3++;
            }
            this.hasSimpleDefinition = false;
        }
    }

    public final void c() {
        for (int i = 0; i < this.i; i++) {
            ArrayRow arrayRow = this.f[i];
            arrayRow.a.computedValue = arrayRow.b;
        }
    }

    public SolverVariable createErrorVariable(int i, String str) {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.errors++;
        }
        if (this.h + 1 >= this.e) {
            e();
        }
        SolverVariable solverVariableA = a(SolverVariable.Type.ERROR, str);
        int i2 = this.b + 1;
        this.b = i2;
        this.h++;
        solverVariableA.id = i2;
        solverVariableA.strength = i;
        this.k.d[i2] = solverVariableA;
        this.c.addError(solverVariableA);
        return solverVariableA;
    }

    public SolverVariable createExtraVariable() {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.extravariables++;
        }
        if (this.h + 1 >= this.e) {
            e();
        }
        SolverVariable solverVariableA = a(SolverVariable.Type.SLACK, null);
        int i = this.b + 1;
        this.b = i;
        this.h++;
        solverVariableA.id = i;
        this.k.d[i] = solverVariableA;
        return solverVariableA;
    }

    public SolverVariable createObjectVariable(Object obj) {
        SolverVariable solverVariable = null;
        if (obj == null) {
            return null;
        }
        if (this.h + 1 >= this.e) {
            e();
        }
        if (obj instanceof ConstraintAnchor) {
            ConstraintAnchor constraintAnchor = (ConstraintAnchor) obj;
            solverVariable = constraintAnchor.getSolverVariable();
            Cache cache = this.k;
            if (solverVariable == null) {
                constraintAnchor.resetSolverVariable(cache);
                solverVariable = constraintAnchor.getSolverVariable();
            }
            int i = solverVariable.id;
            if (i != -1 && i <= this.b && cache.d[i] != null) {
                return solverVariable;
            }
            if (i != -1) {
                solverVariable.reset();
            }
            int i2 = this.b + 1;
            this.b = i2;
            this.h++;
            solverVariable.id = i2;
            solverVariable.e = SolverVariable.Type.UNRESTRICTED;
            cache.d[i2] = solverVariable;
        }
        return solverVariable;
    }

    public ArrayRow createRow() {
        boolean z = OPTIMIZED_ENGINE;
        Cache cache = this.k;
        if (z) {
            ArrayRow arrayRow = (ArrayRow) cache.a.b();
            if (arrayRow != null) {
                arrayRow.reset();
                return arrayRow;
            }
            a aVar = new a(cache);
            OPTIMIZED_ARRAY_ROW_CREATION++;
            return aVar;
        }
        ArrayRow arrayRow2 = (ArrayRow) cache.b.b();
        if (arrayRow2 != null) {
            arrayRow2.reset();
            return arrayRow2;
        }
        ArrayRow arrayRow3 = new ArrayRow(cache);
        ARRAY_ROW_CREATION++;
        return arrayRow3;
    }

    public SolverVariable createSlackVariable() {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.slackvariables++;
        }
        if (this.h + 1 >= this.e) {
            e();
        }
        SolverVariable solverVariableA = a(SolverVariable.Type.SLACK, null);
        int i = this.b + 1;
        this.b = i;
        this.h++;
        solverVariableA.id = i;
        this.k.d[i] = solverVariableA;
        return solverVariableA;
    }

    public final void d() {
        StringBuilder sb = new StringBuilder("Display Rows (");
        sb.append(this.i);
        sb.append("x");
        System.out.println(b2.r(sb, ")\n", this.h));
    }

    public void displayReadableRows() {
        Cache cache;
        d();
        String strR = b2.r(new StringBuilder(" num vars "), "\n", this.b);
        int i = 0;
        while (true) {
            int i2 = this.b + 1;
            cache = this.k;
            if (i >= i2) {
                break;
            }
            SolverVariable solverVariable = cache.d[i];
            if (solverVariable != null && solverVariable.isFinalValue) {
                strR = strR + " $[" + i + "] => " + solverVariable + " = " + solverVariable.computedValue + "\n";
            }
            i++;
        }
        String strConcat = strR.concat("\n");
        for (int i3 = 0; i3 < this.b + 1; i3++) {
            SolverVariable[] solverVariableArr = cache.d;
            SolverVariable solverVariable2 = solverVariableArr[i3];
            if (solverVariable2 != null && solverVariable2.h) {
                strConcat = strConcat + " ~[" + i3 + "] => " + solverVariable2 + " = " + solverVariableArr[solverVariable2.i] + " + " + solverVariable2.j + "\n";
            }
        }
        String strConcat2 = strConcat.concat("\n\n #  ");
        for (int i4 = 0; i4 < this.i; i4++) {
            strConcat2 = strConcat2.concat(this.f[i4].c()).concat("\n #  ");
        }
        PriorityGoalRow priorityGoalRow = this.c;
        if (priorityGoalRow != null) {
            strConcat2 = strConcat2 + "Goal: " + priorityGoalRow + "\n";
        }
        System.out.println(strConcat2);
    }

    public void displayVariablesReadableRows() {
        d();
        String strConcat = "";
        for (int i = 0; i < this.i; i++) {
            if (this.f[i].a.e == SolverVariable.Type.UNRESTRICTED) {
                strConcat = strConcat.concat(this.f[i].c()).concat("\n");
            }
        }
        System.out.println(strConcat + this.c + "\n");
    }

    public final void e() {
        int i = this.d * 2;
        this.d = i;
        this.f = (ArrayRow[]) Arrays.copyOf(this.f, i);
        Cache cache = this.k;
        cache.d = (SolverVariable[]) Arrays.copyOf(cache.d, this.d);
        int i2 = this.d;
        this.g = new boolean[i2];
        this.e = i2;
        this.j = i2;
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.tableSizeIncrease++;
            metrics.maxTableSize = Math.max(metrics.maxTableSize, i2);
            Metrics metrics2 = sMetrics;
            metrics2.lastTableSize = metrics2.maxTableSize;
        }
    }

    public final void f(PriorityGoalRow priorityGoalRow) {
        Cache cache;
        float f;
        Metrics metrics = sMetrics;
        long j = 1;
        if (metrics != null) {
            metrics.minimizeGoal++;
            metrics.maxVariables = Math.max(metrics.maxVariables, this.h);
            Metrics metrics2 = sMetrics;
            metrics2.maxRows = Math.max(metrics2.maxRows, this.i);
        }
        int i = 0;
        while (i < this.i) {
            ArrayRow arrayRow = this.f[i];
            if (arrayRow.a.e != SolverVariable.Type.UNRESTRICTED) {
                float f2 = arrayRow.b;
                float f3 = qf.HUE_RED;
                if (f2 < qf.HUE_RED) {
                    boolean z = false;
                    int i2 = 0;
                    while (!z) {
                        Metrics metrics3 = sMetrics;
                        if (metrics3 != null) {
                            metrics3.bfs += j;
                        }
                        i2++;
                        float f4 = Float.MAX_VALUE;
                        int i3 = 0;
                        int i4 = -1;
                        int i5 = -1;
                        int i6 = 0;
                        while (true) {
                            int i7 = this.i;
                            cache = this.k;
                            if (i3 >= i7) {
                                break;
                            }
                            ArrayRow arrayRow2 = this.f[i3];
                            long j2 = j;
                            if (arrayRow2.a.e == SolverVariable.Type.UNRESTRICTED || arrayRow2.d || arrayRow2.b >= f3) {
                                f = f3;
                            } else if (SKIP_COLUMNS) {
                                int currentSize = arrayRow2.variables.getCurrentSize();
                                int i8 = 0;
                                while (i8 < currentSize) {
                                    SolverVariable variable = arrayRow2.variables.getVariable(i8);
                                    float f5 = f3;
                                    float f6 = arrayRow2.variables.get(variable);
                                    if (f6 > f5) {
                                        for (int i9 = 0; i9 < 9; i9++) {
                                            float f7 = variable.c[i9] / f6;
                                            if ((f7 < f4 && i9 == i6) || i9 > i6) {
                                                i6 = i9;
                                                i5 = variable.id;
                                                i4 = i3;
                                                f4 = f7;
                                            }
                                        }
                                    }
                                    i8++;
                                    f3 = f5;
                                }
                                f = f3;
                            } else {
                                f = f3;
                                for (int i10 = 1; i10 < this.h; i10++) {
                                    SolverVariable solverVariable = cache.d[i10];
                                    float f8 = arrayRow2.variables.get(solverVariable);
                                    if (f8 > f) {
                                        for (int i11 = 0; i11 < 9; i11++) {
                                            float f9 = solverVariable.c[i11] / f8;
                                            if ((f9 < f4 && i11 == i6) || i11 > i6) {
                                                i5 = i10;
                                                i6 = i11;
                                                f4 = f9;
                                                i4 = i3;
                                            }
                                        }
                                    }
                                }
                            }
                            i3++;
                            j = j2;
                            f3 = f;
                        }
                        long j3 = j;
                        float f10 = f3;
                        if (i4 != -1) {
                            ArrayRow arrayRow3 = this.f[i4];
                            arrayRow3.a.b = -1;
                            Metrics metrics4 = sMetrics;
                            if (metrics4 != null) {
                                metrics4.pivots += j3;
                            }
                            arrayRow3.b(cache.d[i5]);
                            SolverVariable solverVariable2 = arrayRow3.a;
                            solverVariable2.b = i4;
                            solverVariable2.updateReferencesWithNewDefinition(this, arrayRow3);
                        } else {
                            z = true;
                        }
                        if (i2 > this.h / 2) {
                            z = true;
                        }
                        j = j3;
                        f3 = f10;
                    }
                    break;
                }
            }
            i++;
            j = j;
        }
        g(priorityGoalRow);
        c();
    }

    public void fillMetrics(Metrics metrics) {
        sMetrics = metrics;
    }

    public final void g(hs0 hs0Var) {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.optimize++;
        }
        for (int i = 0; i < this.h; i++) {
            this.g[i] = false;
        }
        boolean z = false;
        int i2 = 0;
        while (!z) {
            Metrics metrics2 = sMetrics;
            if (metrics2 != null) {
                metrics2.iterations++;
            }
            i2++;
            if (i2 >= this.h * 2) {
                return;
            }
            if (hs0Var.getKey() != null) {
                this.g[hs0Var.getKey().id] = true;
            }
            SolverVariable pivotCandidate = hs0Var.getPivotCandidate(this, this.g);
            if (pivotCandidate != null) {
                boolean[] zArr = this.g;
                int i3 = pivotCandidate.id;
                if (zArr[i3]) {
                    return;
                } else {
                    zArr[i3] = true;
                }
            }
            if (pivotCandidate != null) {
                float f = Float.MAX_VALUE;
                int i4 = -1;
                for (int i5 = 0; i5 < this.i; i5++) {
                    ArrayRow arrayRow = this.f[i5];
                    if (arrayRow.a.e != SolverVariable.Type.UNRESTRICTED && !arrayRow.d && arrayRow.variables.contains(pivotCandidate)) {
                        float f2 = arrayRow.variables.get(pivotCandidate);
                        if (f2 < qf.HUE_RED) {
                            float f3 = (-arrayRow.b) / f2;
                            if (f3 < f) {
                                i4 = i5;
                                f = f3;
                            }
                        }
                    }
                }
                if (i4 > -1) {
                    ArrayRow arrayRow2 = this.f[i4];
                    arrayRow2.a.b = -1;
                    Metrics metrics3 = sMetrics;
                    if (metrics3 != null) {
                        metrics3.pivots++;
                    }
                    arrayRow2.b(pivotCandidate);
                    SolverVariable solverVariable = arrayRow2.a;
                    solverVariable.b = i4;
                    solverVariable.updateReferencesWithNewDefinition(this, arrayRow2);
                }
            } else {
                z = true;
            }
        }
    }

    public Cache getCache() {
        return this.k;
    }

    public int getMemoryUsed() {
        int iSizeInBytes = 0;
        for (int i = 0; i < this.i; i++) {
            ArrayRow arrayRow = this.f[i];
            if (arrayRow != null) {
                iSizeInBytes += arrayRow.variables.sizeInBytes() + (arrayRow.a != null ? 4 : 0) + 8;
            }
        }
        return iSizeInBytes;
    }

    public int getNumEquations() {
        return this.i;
    }

    public int getNumVariables() {
        return this.b;
    }

    public int getObjectVariableValue(Object obj) {
        SolverVariable solverVariable = ((ConstraintAnchor) obj).getSolverVariable();
        if (solverVariable != null) {
            return (int) (solverVariable.computedValue + 0.5f);
        }
        return 0;
    }

    public final void h() {
        boolean z = OPTIMIZED_ENGINE;
        Cache cache = this.k;
        int i = 0;
        if (z) {
            while (i < this.i) {
                ArrayRow arrayRow = this.f[i];
                if (arrayRow != null) {
                    cache.a.c(arrayRow);
                }
                this.f[i] = null;
                i++;
            }
            return;
        }
        while (i < this.i) {
            ArrayRow arrayRow2 = this.f[i];
            if (arrayRow2 != null) {
                cache.b.c(arrayRow2);
            }
            this.f[i] = null;
            i++;
        }
    }

    public void minimize() {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.minimize++;
        }
        PriorityGoalRow priorityGoalRow = this.c;
        if (priorityGoalRow.isEmpty()) {
            c();
            return;
        }
        if (!this.graphOptimizer && !this.newgraphOptimizer) {
            f(priorityGoalRow);
            return;
        }
        Metrics metrics2 = sMetrics;
        if (metrics2 != null) {
            metrics2.graphOptimizer++;
        }
        for (int i = 0; i < this.i; i++) {
            if (!this.f[i].d) {
                f(priorityGoalRow);
                return;
            }
        }
        Metrics metrics3 = sMetrics;
        if (metrics3 != null) {
            metrics3.fullySolved++;
        }
        c();
    }

    public void removeRow(ArrayRow arrayRow) {
        SolverVariable solverVariable;
        int i;
        if (!arrayRow.d || (solverVariable = arrayRow.a) == null) {
            return;
        }
        int i2 = solverVariable.b;
        if (i2 != -1) {
            while (true) {
                i = this.i - 1;
                if (i2 >= i) {
                    break;
                }
                ArrayRow[] arrayRowArr = this.f;
                int i3 = i2 + 1;
                ArrayRow arrayRow2 = arrayRowArr[i3];
                SolverVariable solverVariable2 = arrayRow2.a;
                if (solverVariable2.b == i3) {
                    solverVariable2.b = i2;
                }
                arrayRowArr[i2] = arrayRow2;
                i2 = i3;
            }
            this.i = i;
        }
        SolverVariable solverVariable3 = arrayRow.a;
        if (!solverVariable3.isFinalValue) {
            solverVariable3.setFinalValue(this, arrayRow.b);
        }
        boolean z = OPTIMIZED_ENGINE;
        Cache cache = this.k;
        if (z) {
            cache.a.c(arrayRow);
        } else {
            cache.b.c(arrayRow);
        }
    }

    public void reset() {
        Cache cache;
        int i = 0;
        while (true) {
            cache = this.k;
            SolverVariable[] solverVariableArr = cache.d;
            if (i >= solverVariableArr.length) {
                break;
            }
            SolverVariable solverVariable = solverVariableArr[i];
            if (solverVariable != null) {
                solverVariable.reset();
            }
            i++;
        }
        gc1 gc1Var = cache.c;
        SolverVariable[] solverVariableArr2 = this.l;
        int length = this.m;
        gc1Var.getClass();
        if (length > solverVariableArr2.length) {
            length = solverVariableArr2.length;
        }
        for (int i2 = 0; i2 < length; i2++) {
            SolverVariable solverVariable2 = solverVariableArr2[i2];
            int i3 = gc1Var.c;
            Object[] objArr = gc1Var.b;
            if (i3 < objArr.length) {
                objArr[i3] = solverVariable2;
                gc1Var.c = i3 + 1;
            }
        }
        this.m = 0;
        Arrays.fill(cache.d, (Object) null);
        this.b = 0;
        this.c.clear();
        this.h = 1;
        for (int i4 = 0; i4 < this.i; i4++) {
            ArrayRow arrayRow = this.f[i4];
        }
        h();
        this.i = 0;
        if (OPTIMIZED_ENGINE) {
            this.n = new a(cache);
        } else {
            this.n = new ArrayRow(cache);
        }
    }

    public ArrayRow addEquality(SolverVariable solverVariable, SolverVariable solverVariable2, int i, int i2) {
        Metrics metrics = sMetrics;
        if (metrics != null) {
            metrics.mSimpleEquations++;
        }
        if (USE_BASIC_SYNONYMS && i2 == 8 && solverVariable2.isFinalValue && solverVariable.b == -1) {
            solverVariable.setFinalValue(this, solverVariable2.computedValue + i);
            return null;
        }
        ArrayRow arrayRowCreateRow = createRow();
        arrayRowCreateRow.createRowEquals(solverVariable, solverVariable2, i);
        if (i2 != 8) {
            arrayRowCreateRow.addError(this, i2);
        }
        addConstraint(arrayRowCreateRow);
        return arrayRowCreateRow;
    }
}
