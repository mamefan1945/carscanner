package defpackage;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.descriptors.SerialKind;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ws1 implements SerialDescriptor, qi {
    public final String a;
    public final SerialKind b;
    public final int c;
    public final List d;
    public final HashSet e;
    public final String[] f;
    public final SerialDescriptor[] g;
    public final List[] h;
    public final boolean[] i;
    public final Map j;
    public final SerialDescriptor[] k;
    public final j02 l;

    public ws1(String str, SerialKind serialKind, int i, List list, mn mnVar) {
        serialKind.getClass();
        list.getClass();
        this.a = str;
        this.b = serialKind;
        this.c = i;
        this.d = mnVar.b;
        ArrayList arrayList = mnVar.c;
        HashSet hashSet = new HashSet(wv0.B(wo.z(arrayList, 12)));
        uo.V(arrayList, hashSet);
        this.e = hashSet;
        String[] strArr = (String[]) arrayList.toArray(new String[0]);
        this.f = strArr;
        this.g = px2.f(mnVar.e);
        this.h = (List[]) mnVar.f.toArray(new List[0]);
        this.i = uo.U(mnVar.g);
        strArr.getClass();
        pb pbVar = new pb(new ob(strArr, (byte) 0), (byte) 1);
        ArrayList arrayList2 = new ArrayList(wo.z(pbVar, 10));
        Iterator it = pbVar.iterator();
        while (true) {
            v vVar = (v) it;
            if (!((Iterator) vVar.c).hasNext()) {
                this.j = wv0.D(arrayList2);
                this.k = px2.f(list);
                this.l = new j02(new ob(this, (byte) 19));
                return;
            }
            sk0 sk0Var = (sk0) vVar.next();
            arrayList2.add(new z91(sk0Var.b, Integer.valueOf(sk0Var.a)));
        }
    }

    @Override // defpackage.qi
    public final Set a() {
        return this.e;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof ws1) {
            SerialDescriptor serialDescriptor = (SerialDescriptor) obj;
            if (this.a.equals(serialDescriptor.getSerialName()) && Arrays.equals(this.k, ((ws1) obj).k)) {
                int elementsCount = serialDescriptor.getElementsCount();
                int i = this.c;
                if (i == elementsCount) {
                    for (int i2 = 0; i2 < i; i2++) {
                        SerialDescriptor[] serialDescriptorArr = this.g;
                        if (im0.c(serialDescriptorArr[i2].getSerialName(), serialDescriptor.getElementDescriptor(i2).getSerialName()) && im0.c(serialDescriptorArr[i2].getKind(), serialDescriptor.getElementDescriptor(i2).getKind())) {
                        }
                    }
                    return true;
                }
            }
        }
        return false;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getAnnotations() {
        return this.d;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getElementAnnotations(int i) {
        return this.h[i];
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialDescriptor getElementDescriptor(int i) {
        return this.g[i];
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementIndex(String str) {
        str.getClass();
        Integer num = (Integer) this.j.get(str);
        if (num != null) {
            return num.intValue();
        }
        return -3;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getElementName(int i) {
        return this.f[i];
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementsCount() {
        return this.c;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final SerialKind getKind() {
        return this.b;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getSerialName() {
        return this.a;
    }

    public final int hashCode() {
        return ((Number) this.l.getValue()).intValue();
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isElementOptional(int i) {
        return this.i[i];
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
        return pw2.o(this);
    }
}
