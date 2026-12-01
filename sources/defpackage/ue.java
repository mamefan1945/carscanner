package defpackage;

import android.graphics.drawable.Drawable;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import com.google.android.material.progressindicator.BaseProgressIndicator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ue extends Animatable2Compat.AnimationCallback {
    public final /* synthetic */ BaseProgressIndicator b;

    public ue(BaseProgressIndicator baseProgressIndicator) {
        this.b = baseProgressIndicator;
    }

    @Override // androidx.vectordrawable.graphics.drawable.Animatable2Compat.AnimationCallback
    public final void onAnimationEnd(Drawable drawable) {
        super.onAnimationEnd(drawable);
        BaseProgressIndicator baseProgressIndicator = this.b;
        if (baseProgressIndicator.isIndeterminateModeChangeRequested) {
            return;
        }
        baseProgressIndicator.setVisibility(baseProgressIndicator.visibilityAfterHide);
    }
}
