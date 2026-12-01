package defpackage;

import java.util.List;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.descriptors.SerialKind;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ed1 implements SerialDescriptor {
    public final SerialDescriptor a;
    public final String b;

    public ed1(SerialDescriptor serialDescriptor) {
        serialDescriptor.getClass();
        this.a = serialDescriptor;
        this.b = serialDescriptor.getSerialName() + "Array";
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ed1)) {
            return false;
        }
        ed1 ed1Var = (ed1) obj;
        return im0.c(this.a, ed1Var.a) && this.b.equals(ed1Var.b);
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getAnnotations() {
        return y40.INSTANCE;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getElementAnnotations(int i) {
        if (i >= 0) {
            return y40.INSTANCE;
        }
        p5.i(b2.s(b2.t(i, "Illegal index ", ", "), this.b, " expects only non-negative indices"));
        return null;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialDescriptor getElementDescriptor(int i) {
        if (i >= 0) {
            return this.a;
        }
        p5.i(b2.s(b2.t(i, "Illegal index ", ", "), this.b, " expects only non-negative indices"));
        return null;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementIndex(String str) {
        Integer numValueOf;
        boolean z;
        int i;
        int i2;
        str.getClass();
        px2.e(10);
        int length = str.length();
        if (length != 0) {
            char cCharAt = str.charAt(0);
            int i3 = -2147483647;
            if (cCharAt < '0') {
                i = 1;
                if (length != 1) {
                    if (cCharAt == '+') {
                        z = false;
                    } else if (cCharAt == '-') {
                        i3 = Integer.MIN_VALUE;
                        z = true;
                    }
                }
                numValueOf = null;
                break;
            }
            z = false;
            i = 0;
            int i4 = 0;
            int i5 = -59652323;
            while (true) {
                if (i >= length) {
                    if (!z) {
                        numValueOf = Integer.valueOf(-i4);
                        break;
                    }
                    numValueOf = Integer.valueOf(i4);
                    break;
                }
                int iDigit = Character.digit((int) str.charAt(i), 10);
                if (iDigit < 0 || ((i4 < i5 && (i5 != -59652323 || i4 < (i5 = i3 / 10))) || (i2 = i4 * 10) < i3 + iDigit)) {
                    numValueOf = null;
                    break;
                }
                i4 = i2 - iDigit;
                i++;
            }
        } else {
            numValueOf = null;
            break;
        }
        if (numValueOf != null) {
            return numValueOf.intValue();
        }
        jj1.h(str.concat(" is not a valid list index"));
        return 0;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getElementName(int i) {
        return String.valueOf(i);
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementsCount() {
        return 1;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialKind getKind() {
        return dz1.INSTANCE;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getSerialName() {
        return this.b;
    }

    public final int hashCode() {
        return this.b.hashCode() + (this.a.hashCode() * 31);
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isElementOptional(int i) {
        if (i >= 0) {
            return false;
        }
        p5.i(b2.s(b2.t(i, "Illegal index ", ", "), this.b, " expects only non-negative indices"));
        return false;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isInline() {
        return false;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isNullable() {
        return false;
    }

    public final String toString() {
        return this.b + '(' + this.a + ')';
    }
}
