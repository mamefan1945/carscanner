package defpackage;

import android.graphics.drawable.Animatable;
import androidx.vectordrawable.graphics.drawable.AnimatedVectorDrawableCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y6 extends b43 {
    public final /* synthetic */ byte c;
    public final Animatable d;

    public /* synthetic */ y6(Animatable animatable, byte b) {
        this.c = b;
        this.d = animatable;
    }

    @Override // defpackage.b43
    public final void x() {
        switch (this.c) {
            case 0:
                this.d.start();
                break;
            default:
                ((AnimatedVectorDrawableCompat) this.d).start();
                break;
        }
    }

    @Override // defpackage.b43
    public final void z() {
        switch (this.c) {
            case 0:
                this.d.stop();
                break;
            default:
                ((AnimatedVectorDrawableCompat) this.d).stop();
                break;
        }
    }
}
