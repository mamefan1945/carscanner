package androidx.constraintlayout.motion.utils;

import android.view.View;
import androidx.constraintlayout.core.motion.utils.KeyCycleOscillator;
import defpackage.kc2;
import defpackage.lc2;
import defpackage.mc2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ViewOscillator extends KeyCycleOscillator {
    public static ViewOscillator makeSpline(String str) {
        if (str.startsWith("CUSTOM")) {
            return new lc2();
        }
        switch (str) {
            case "rotationX":
                return new kc2((byte) 3);
            case "rotationY":
                return new kc2((byte) 4);
            case "translationX":
                return new kc2((byte) 7);
            case "translationY":
                return new kc2((byte) 8);
            case "translationZ":
                return new kc2((byte) 9);
            case "progress":
                mc2 mc2Var = new mc2();
                mc2Var.g = false;
                return mc2Var;
            case "scaleX":
                return new kc2((byte) 5);
            case "scaleY":
                return new kc2((byte) 6);
            case "waveVariesBy":
                return new kc2((byte) 0);
            case "rotation":
                return new kc2((byte) 2);
            case "elevation":
                return new kc2((byte) 1);
            case "transitionPathRotate":
                return new PathRotateSet();
            case "alpha":
                return new kc2((byte) 0);
            case "waveOffset":
                return new kc2((byte) 0);
            default:
                return null;
        }
    }

    public abstract void setProperty(View view, float f);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PathRotateSet extends ViewOscillator {
        public void setPathRotate(View view, float f, double d, double d2) {
            view.setRotation(get(f) + ((float) Math.toDegrees(Math.atan2(d2, d))));
        }

        @Override // androidx.constraintlayout.motion.utils.ViewOscillator
        public void setProperty(View view, float f) {
        }
    }
}
