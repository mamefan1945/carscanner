package androidx.window.layout;

import android.graphics.Rect;
import defpackage.im0;
import defpackage.ug;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WindowMetrics {
    public final ug a;
    public final float b;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public WindowMetrics(Rect rect, float f) {
        this(new ug(rect), f);
        rect.getClass();
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!WindowMetrics.class.equals(obj != null ? obj.getClass() : null)) {
            return false;
        }
        obj.getClass();
        WindowMetrics windowMetrics = (WindowMetrics) obj;
        return im0.c(this.a, windowMetrics.a) && this.b == windowMetrics.b;
    }

    public final Rect getBounds() {
        ug ugVar = this.a;
        ugVar.getClass();
        return new Rect(ugVar.a, ugVar.b, ugVar.c, ugVar.d);
    }

    public final float getDensity() {
        return this.b;
    }

    public final float getHeightDp() {
        return getBounds().height() / this.b;
    }

    public final float getWidthDp() {
        return getBounds().width() / this.b;
    }

    public final int hashCode() {
        return Float.floatToIntBits(this.b) + (this.a.hashCode() * 31);
    }

    public final String toString() {
        return "WindowMetrics(_bounds=" + this.a + ", density=" + this.b + ')';
    }

    public WindowMetrics(ug ugVar, float f) {
        ugVar.getClass();
        this.a = ugVar;
        this.b = f;
    }
}
