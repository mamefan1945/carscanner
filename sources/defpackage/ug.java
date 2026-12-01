package defpackage;

import android.graphics.Rect;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ug {
    public static final tg Companion = new tg();
    public static final ug e = new ug(0, 0, 0, 0);
    public final int a;
    public final int b;
    public final int c;
    public final int d;

    public ug(int i, int i2, int i3, int i4) {
        this.a = i;
        this.b = i2;
        this.c = i3;
        this.d = i4;
        if (i > i3) {
            p5.i(b2.l(i, "Left must be less than or equal to right, left: ", ", right: ", i3));
            throw null;
        }
        if (i2 <= i4) {
            return;
        }
        p5.i(b2.l(i2, "top must be less than or equal to bottom, top: ", ", bottom: ", i4));
        throw null;
    }

    public final int a() {
        return this.d - this.b;
    }

    public final int b() {
        return this.c - this.a;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!ug.class.equals(obj != null ? obj.getClass() : null)) {
            return false;
        }
        obj.getClass();
        ug ugVar = (ug) obj;
        return this.a == ugVar.a && this.b == ugVar.b && this.c == ugVar.c && this.d == ugVar.d;
    }

    public final int hashCode() {
        return (((((this.a * 31) + this.b) * 31) + this.c) * 31) + this.d;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(ug.class.getSimpleName());
        sb.append(" { [");
        sb.append(this.a);
        sb.append(',');
        sb.append(this.b);
        sb.append(',');
        sb.append(this.c);
        sb.append(',');
        return b2.r(sb, "] }", this.d);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ug(Rect rect) {
        this(rect.left, rect.top, rect.right, rect.bottom);
        rect.getClass();
    }
}
