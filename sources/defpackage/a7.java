package defpackage;

import android.animation.ObjectAnimator;
import android.graphics.drawable.AnimationDrawable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a7 extends b43 {
    public final ObjectAnimator c;
    public final boolean d;

    public a7(AnimationDrawable animationDrawable, boolean z, boolean z2) {
        int numberOfFrames = animationDrawable.getNumberOfFrames();
        int i = z ? numberOfFrames - 1 : 0;
        int i2 = z ? 0 : numberOfFrames - 1;
        b7 b7Var = new b7();
        int numberOfFrames2 = animationDrawable.getNumberOfFrames();
        b7Var.b = numberOfFrames2;
        int[] iArr = b7Var.a;
        if (iArr == null || iArr.length < numberOfFrames2) {
            iArr = new int[numberOfFrames2];
            b7Var.a = iArr;
        }
        int i3 = 0;
        for (int i4 = 0; i4 < numberOfFrames2; i4++) {
            int duration = animationDrawable.getDuration(z ? (numberOfFrames2 - i4) - 1 : i4);
            iArr[i4] = duration;
            i3 += duration;
        }
        b7Var.c = i3;
        ObjectAnimator objectAnimatorOfInt = ObjectAnimator.ofInt(animationDrawable, "currentIndex", i, i2);
        objectAnimatorOfInt.setAutoCancel(true);
        objectAnimatorOfInt.setDuration(b7Var.c);
        objectAnimatorOfInt.setInterpolator(b7Var);
        this.d = z2;
        this.c = objectAnimatorOfInt;
    }

    @Override // defpackage.b43
    public final boolean c() {
        return this.d;
    }

    @Override // defpackage.b43
    public final void w() {
        this.c.reverse();
    }

    @Override // defpackage.b43
    public final void x() {
        this.c.start();
    }

    @Override // defpackage.b43
    public final void z() {
        this.c.cancel();
    }
}
