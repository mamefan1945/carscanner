package defpackage;

import android.view.View;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.motion.utils.ViewTimeCycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kd2 extends ViewTimeCycle {
    public final /* synthetic */ byte a;

    @Override // androidx.constraintlayout.motion.utils.ViewTimeCycle
    public final boolean setProperty(View view, float f, long j, KeyCache keyCache) {
        switch (this.a) {
            case 0:
                view.setAlpha(get(f, j, view, keyCache));
                break;
            case 1:
                view.setElevation(get(f, j, view, keyCache));
                break;
            case 2:
                view.setRotation(get(f, j, view, keyCache));
                break;
            case 3:
                view.setRotationX(get(f, j, view, keyCache));
                break;
            case 4:
                view.setRotationY(get(f, j, view, keyCache));
                break;
            case 5:
                view.setScaleX(get(f, j, view, keyCache));
                break;
            case 6:
                view.setScaleY(get(f, j, view, keyCache));
                break;
            case 7:
                view.setTranslationX(get(f, j, view, keyCache));
                break;
            case 8:
                view.setTranslationY(get(f, j, view, keyCache));
                break;
            default:
                view.setTranslationZ(get(f, j, view, keyCache));
                break;
        }
        return this.mContinue;
    }
}
