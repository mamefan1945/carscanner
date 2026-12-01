package androidx.constraintlayout.core.parser;

import defpackage.b2;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CLNumber extends CLElement {
    public float c;

    public CLNumber(char[] cArr) {
        super(cArr);
        this.c = Float.NaN;
    }

    public static CLElement allocate(char[] cArr) {
        return new CLNumber(cArr);
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof CLNumber) {
            float f = getFloat();
            float f2 = ((CLNumber) obj).getFloat();
            if ((Float.isNaN(f) && Float.isNaN(f2)) || f == f2) {
                return true;
            }
        }
        return false;
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final float getFloat() {
        if (Float.isNaN(this.c) && hasContent()) {
            this.c = Float.parseFloat(content());
        }
        return this.c;
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final int getInt() {
        if (Float.isNaN(this.c) && hasContent()) {
            this.c = Integer.parseInt(content());
        }
        return (int) this.c;
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final int hashCode() {
        int iHashCode = super.hashCode() * 31;
        float f = this.c;
        return iHashCode + (f != qf.HUE_RED ? Float.floatToIntBits(f) : 0);
    }

    public boolean isInt() {
        float f = getFloat();
        return ((float) ((int) f)) == f;
    }

    public void putValue(float f) {
        this.c = f;
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final String toFormattedJSON(int i, int i2) {
        StringBuilder sb = new StringBuilder();
        addIndent(sb, i);
        float f = getFloat();
        int i3 = (int) f;
        if (i3 == f) {
            sb.append(i3);
        } else {
            sb.append(f);
        }
        return sb.toString();
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final String toJSON() {
        float f = getFloat();
        int i = (int) f;
        if (i == f) {
            return b2.j(i, "");
        }
        return "" + f;
    }

    public CLNumber(float f) {
        super(null);
        this.c = f;
    }
}
