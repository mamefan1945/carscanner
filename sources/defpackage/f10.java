package defpackage;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Rect;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f10 {
    public final ve a;

    public f10(ve veVar) {
        this.a = veVar;
    }

    public abstract void a(Canvas canvas, Rect rect, float f, boolean z, boolean z2);

    public abstract void c(Canvas canvas, Paint paint, e10 e10Var, int i);

    public abstract void d(Canvas canvas, Paint paint, float f, float f2, int i, int i2, int i3);

    public int e() {
        return ((gs0) this.a).trackThickness;
    }

    public int f() {
        return -1;
    }

    public void b(Canvas canvas, Paint paint, int i, int i2) {
    }
}
