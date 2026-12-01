package androidx.constraintlayout.core.motion.utils;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StepCurve extends Easing {
    public MonotonicCurveFit c;

    @Override // androidx.constraintlayout.core.motion.utils.Easing
    public final double get(double d) {
        return this.c.getPos(d, 0);
    }

    @Override // androidx.constraintlayout.core.motion.utils.Easing
    public final double getDiff(double d) {
        return this.c.getSlope(d, 0);
    }
}
