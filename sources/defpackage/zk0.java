package defpackage;

import java.util.Arrays;
import kotlinx.serialization.descriptors.SerialDescriptor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class zk0 extends nb1 {
    public final boolean l;

    public zk0(String str, al0 al0Var) {
        super(str, al0Var, 1);
        this.l = true;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof zk0) {
            SerialDescriptor serialDescriptor = (SerialDescriptor) obj;
            if (this.a.equals(serialDescriptor.getSerialName())) {
                zk0 zk0Var = (zk0) obj;
                if (zk0Var.l && Arrays.equals((SerialDescriptor[]) this.j.getValue(), (SerialDescriptor[]) zk0Var.j.getValue())) {
                    int elementsCount = serialDescriptor.getElementsCount();
                    int i = this.c;
                    if (i == elementsCount) {
                        for (int i2 = 0; i2 < i; i2++) {
                            if (im0.c(getElementDescriptor(i2).getSerialName(), serialDescriptor.getElementDescriptor(i2).getSerialName()) && im0.c(getElementDescriptor(i2).getKind(), serialDescriptor.getElementDescriptor(i2).getKind())) {
                            }
                        }
                        return true;
                    }
                }
            }
        }
        return false;
    }

    @Override // defpackage.nb1
    public final int hashCode() {
        return super.hashCode() * 31;
    }

    @Override // defpackage.nb1, kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isInline() {
        return this.l;
    }
}
