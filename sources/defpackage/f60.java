package defpackage;

import kotlin.jvm.functions.Function0;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.descriptors.SerialKind;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class f60 extends nb1 {
    public final ys1 l;
    public final j02 m;

    public f60(final String str, final int i) {
        super(str, null, i);
        this.l = ys1.INSTANCE;
        this.m = new j02(new Function0() { // from class: e60
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                int i2 = i;
                SerialDescriptor[] serialDescriptorArr = new SerialDescriptor[i2];
                for (int i3 = 0; i3 < i2; i3++) {
                    String str2 = str + '.' + this.e[i3];
                    ez1 ez1Var = ez1.INSTANCE;
                    SerialDescriptor[] serialDescriptorArr2 = new SerialDescriptor[0];
                    ez1Var.getClass();
                    if (ty1.x(str2)) {
                        jj1.h("Blank serial names are prohibited");
                        return null;
                    }
                    if (ez1Var == cz1.INSTANCE) {
                        jj1.h("For StructureKind.CLASS please use 'buildClassSerialDescriptor' instead");
                        return null;
                    }
                    mn mnVar = new mn(str2);
                    serialDescriptorArr[i3] = new ws1(str2, ez1Var, mnVar.c.size(), nb.J(serialDescriptorArr2), mnVar);
                }
                return serialDescriptorArr;
            }
        });
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !(obj instanceof SerialDescriptor)) {
            return false;
        }
        SerialDescriptor serialDescriptor = (SerialDescriptor) obj;
        return serialDescriptor.getKind() == ys1.INSTANCE && this.a.equals(serialDescriptor.getSerialName()) && im0.c(px2.a(this), px2.a(serialDescriptor));
    }

    @Override // defpackage.nb1, kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialDescriptor getElementDescriptor(int i) {
        return ((SerialDescriptor[]) this.m.getValue())[i];
    }

    @Override // defpackage.nb1, kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialKind getKind() {
        return this.l;
    }

    @Override // defpackage.nb1
    public final int hashCode() {
        int iHashCode = this.a.hashCode();
        v vVar = new v(this);
        int iHashCode2 = 1;
        while (vVar.hasNext()) {
            int i = iHashCode2 * 31;
            String str = (String) vVar.next();
            iHashCode2 = i + (str != null ? str.hashCode() : 0);
        }
        return (iHashCode * 31) + iHashCode2;
    }

    @Override // defpackage.nb1
    public final String toString() {
        return uo.L(new pb(this, (byte) 3), ", ", this.a.concat("("), ")", null, 56);
    }
}
