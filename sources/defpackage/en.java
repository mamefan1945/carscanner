package defpackage;

import android.animation.TypeEvaluator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class en implements TypeEvaluator {
    public static final TypeEvaluator<hn> CIRCULAR_REVEAL = new en();
    public final hn a = new hn();

    @Override // android.animation.TypeEvaluator
    public final Object evaluate(float f, Object obj, Object obj2) {
        hn hnVar = (hn) obj;
        hn hnVar2 = (hn) obj2;
        float fC = tx0.c(hnVar.centerX, hnVar2.centerX, f);
        float fC2 = tx0.c(hnVar.centerY, hnVar2.centerY, f);
        float fC3 = tx0.c(hnVar.radius, hnVar2.radius, f);
        hn hnVar3 = this.a;
        hnVar3.centerX = fC;
        hnVar3.centerY = fC2;
        hnVar3.radius = fC3;
        return hnVar3;
    }
}
