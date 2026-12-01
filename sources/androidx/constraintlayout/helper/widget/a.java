package androidx.constraintlayout.helper.widget;

import defpackage.ek;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements Runnable {
    public final /* synthetic */ Carousel a;

    public a(Carousel carousel) {
        this.a = carousel;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Carousel carousel = this.a;
        carousel.i.setProgress(qf.HUE_RED);
        carousel.h();
        carousel.e.b();
        float velocity = carousel.i.getVelocity();
        if (carousel.s != 2 || velocity <= carousel.t || carousel.h >= carousel.e.count() - 1) {
            return;
        }
        float f = velocity * carousel.p;
        int i = carousel.h;
        if (i != 0 || carousel.g <= i) {
            if (i != carousel.e.count() - 1 || carousel.g >= carousel.h) {
                carousel.i.post(new ek(this, f));
            }
        }
    }
}
