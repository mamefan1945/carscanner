package androidx.constraintlayout.core;

import defpackage.qf;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SolverVariable implements Comparable<SolverVariable> {
    public static final int STRENGTH_BARRIER = 6;
    public static final int STRENGTH_CENTERING = 7;
    public static final int STRENGTH_EQUALITY = 5;
    public static final int STRENGTH_FIXED = 8;
    public static final int STRENGTH_HIGH = 3;
    public static final int STRENGTH_HIGHEST = 4;
    public static final int STRENGTH_LOW = 1;
    public static final int STRENGTH_MEDIUM = 2;
    public static final int STRENGTH_NONE = 0;
    public String a;
    public int b;
    public final float[] c;
    public float computedValue;
    public final float[] d;
    public Type e;
    public ArrayRow[] f;
    public int g;
    public boolean h;
    public int i;
    public int id;
    public boolean inGoal;
    public boolean isFinalValue;
    public float j;
    public int strength;
    public int usageInRowCount;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Type {
        public static final Type CONSTANT;
        public static final Type ERROR;
        public static final Type SLACK;
        public static final Type UNKNOWN;
        public static final Type UNRESTRICTED;
        public static final /* synthetic */ Type[] a;

        static {
            Type type = new Type("UNRESTRICTED", 0);
            UNRESTRICTED = type;
            Type type2 = new Type("CONSTANT", 1);
            CONSTANT = type2;
            Type type3 = new Type("SLACK", 2);
            SLACK = type3;
            Type type4 = new Type("ERROR", 3);
            ERROR = type4;
            Type type5 = new Type("UNKNOWN", 4);
            UNKNOWN = type5;
            a = new Type[]{type, type2, type3, type4, type5};
        }

        public static Type valueOf(String str) {
            return (Type) Enum.valueOf(Type.class, str);
        }

        public static Type[] values() {
            return (Type[]) a.clone();
        }
    }

    public SolverVariable(String str, Type type) {
        this.id = -1;
        this.b = -1;
        this.strength = 0;
        this.isFinalValue = false;
        this.c = new float[9];
        this.d = new float[9];
        this.f = new ArrayRow[16];
        this.g = 0;
        this.usageInRowCount = 0;
        this.h = false;
        this.i = -1;
        this.j = qf.HUE_RED;
        this.a = str;
        this.e = type;
    }

    public final void addToRow(ArrayRow arrayRow) {
        int i = 0;
        while (true) {
            int i2 = this.g;
            ArrayRow[] arrayRowArr = this.f;
            if (i >= i2) {
                if (i2 >= arrayRowArr.length) {
                    arrayRowArr = (ArrayRow[]) Arrays.copyOf(arrayRowArr, arrayRowArr.length * 2);
                    this.f = arrayRowArr;
                }
                int i3 = this.g;
                arrayRowArr[i3] = arrayRow;
                this.g = i3 + 1;
                return;
            }
            if (arrayRowArr[i] == arrayRow) {
                return;
            } else {
                i++;
            }
        }
    }

    public String getName() {
        return this.a;
    }

    public final void removeFromRow(ArrayRow arrayRow) {
        int i = this.g;
        int i2 = 0;
        while (i2 < i) {
            if (this.f[i2] == arrayRow) {
                while (i2 < i - 1) {
                    ArrayRow[] arrayRowArr = this.f;
                    int i3 = i2 + 1;
                    arrayRowArr[i2] = arrayRowArr[i3];
                    i2 = i3;
                }
                this.g--;
                return;
            }
            i2++;
        }
    }

    public void reset() {
        this.a = null;
        this.e = Type.UNKNOWN;
        this.strength = 0;
        this.id = -1;
        this.b = -1;
        this.computedValue = qf.HUE_RED;
        this.isFinalValue = false;
        this.h = false;
        this.i = -1;
        this.j = qf.HUE_RED;
        int i = this.g;
        for (int i2 = 0; i2 < i; i2++) {
            this.f[i2] = null;
        }
        this.g = 0;
        this.usageInRowCount = 0;
        this.inGoal = false;
        Arrays.fill(this.d, qf.HUE_RED);
    }

    public void setFinalValue(LinearSystem linearSystem, float f) {
        this.computedValue = f;
        this.isFinalValue = true;
        this.h = false;
        this.i = -1;
        this.j = qf.HUE_RED;
        int i = this.g;
        this.b = -1;
        for (int i2 = 0; i2 < i; i2++) {
            this.f[i2].updateFromFinalVariable(linearSystem, this, false);
        }
        this.g = 0;
    }

    public void setName(String str) {
        this.a = str;
    }

    public void setSynonym(LinearSystem linearSystem, SolverVariable solverVariable, float f) {
        this.h = true;
        this.i = solverVariable.id;
        this.j = f;
        int i = this.g;
        this.b = -1;
        for (int i2 = 0; i2 < i; i2++) {
            this.f[i2].updateFromSynonymVariable(linearSystem, this, false);
        }
        this.g = 0;
        linearSystem.displayReadableRows();
    }

    public void setType(Type type, String str) {
        this.e = type;
    }

    public final String toString() {
        if (this.a != null) {
            return "" + this.a;
        }
        return "" + this.id;
    }

    public final void updateReferencesWithNewDefinition(LinearSystem linearSystem, ArrayRow arrayRow) {
        int i = this.g;
        for (int i2 = 0; i2 < i; i2++) {
            this.f[i2].updateFromRow(linearSystem, arrayRow, false);
        }
        this.g = 0;
    }

    @Override // java.lang.Comparable
    public int compareTo(SolverVariable solverVariable) {
        return this.id - solverVariable.id;
    }

    public SolverVariable(Type type, String str) {
        this.id = -1;
        this.b = -1;
        this.strength = 0;
        this.isFinalValue = false;
        this.c = new float[9];
        this.d = new float[9];
        this.f = new ArrayRow[16];
        this.g = 0;
        this.usageInRowCount = 0;
        this.h = false;
        this.i = -1;
        this.j = qf.HUE_RED;
        this.e = type;
    }
}
