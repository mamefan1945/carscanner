package androidx.core.view;

import android.animation.ValueAnimator;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements Runnable {
    public final /* synthetic */ View a;
    public final /* synthetic */ WindowInsetsAnimationCompat b;
    public final /* synthetic */ WindowInsetsAnimationCompat.BoundsCompat c;
    public final /* synthetic */ ValueAnimator d;

    public e(View view, WindowInsetsAnimationCompat windowInsetsAnimationCompat, WindowInsetsAnimationCompat.BoundsCompat boundsCompat, ValueAnimator valueAnimator) {
        this.a = view;
        this.b = windowInsetsAnimationCompat;
        this.c = boundsCompat;
        this.d = valueAnimator;
    }

    @Override // java.lang.Runnable
    public final void run() {
        g.l(this.a, this.b, this.c);
        this.d.start();
    }
}
