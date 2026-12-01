package androidx.swiperefreshlayout.widget;

import android.view.animation.Animation;
import android.view.animation.Transformation;
import defpackage.ym;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends Animation {
    public final /* synthetic */ int a;
    public final /* synthetic */ short b;
    public final /* synthetic */ SwipeRefreshLayout c;

    /* JADX WARN: Multi-variable type inference failed */
    public b(SwipeRefreshLayout swipeRefreshLayout, int i, int i2) {
        this.c = swipeRefreshLayout;
        this.a = i;
        this.b = i2;
    }

    @Override // android.view.animation.Animation
    public final void applyTransformation(float f, Transformation transformation) {
        ym ymVar = this.c.mProgress;
        int i = this.a;
        ymVar.setAlpha((int) (((this.b - i) * f) + i));
    }
}
