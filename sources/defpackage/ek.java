package defpackage;

import androidx.constraintlayout.helper.widget.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ek implements Runnable {
    public final /* synthetic */ float a;
    public final /* synthetic */ a b;

    public ek(a aVar, float f) {
        this.b = aVar;
        this.a = f;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.b.a.i.touchAnimateTo(5, 1.0f, this.a);
    }
}
