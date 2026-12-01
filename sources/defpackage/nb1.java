package defpackage;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Set;
import kotlin.jvm.functions.Function0;
import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.descriptors.SerialKind;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class nb1 implements SerialDescriptor, qi {
    public final String a;
    public final al0 b;
    public final int c;
    public int d = -1;
    public final String[] e;
    public final List[] f;
    public final boolean[] g;
    public Map h;
    public final vq0 i;
    public final vq0 j;
    public final vq0 k;

    public nb1(String str, al0 al0Var, int i) {
        this.a = str;
        this.b = al0Var;
        this.c = i;
        String[] strArr = new String[i];
        final byte b = 0;
        for (int i2 = 0; i2 < i; i2++) {
            strArr[i2] = "[UNINITIALIZED]";
        }
        this.e = strArr;
        int i3 = this.c;
        this.f = new List[i3];
        this.g = new boolean[i3];
        z40 z40Var = z40.INSTANCE;
        z40Var.getClass();
        this.h = z40Var;
        dr0 dr0Var = dr0.PUBLICATION;
        this.i = nr2.f(dr0Var, new Function0(this) { // from class: mb1
            public final /* synthetic */ nb1 b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                ArrayList arrayList;
                KSerializer<?>[] kSerializerArr;
                byte b2 = b;
                nb1 nb1Var = this.b;
                switch (b2) {
                    case 0:
                        al0 al0Var2 = nb1Var.b;
                        return al0Var2 != null ? new KSerializer[]{al0Var2.a} : ob1.EMPTY_SERIALIZER_ARRAY;
                    case 1:
                        if (nb1Var.b == null || (kSerializerArr = ob1.EMPTY_SERIALIZER_ARRAY) == null) {
                            arrayList = null;
                        } else {
                            arrayList = new ArrayList(kSerializerArr.length);
                            for (KSerializer<?> kSerializer : kSerializerArr) {
                                arrayList.add(kSerializer.getDescriptor());
                            }
                        }
                        return px2.f(arrayList);
                    default:
                        return Integer.valueOf(pw2.e(nb1Var, (SerialDescriptor[]) nb1Var.j.getValue()));
                }
            }
        });
        final byte b2 = 1;
        this.j = nr2.f(dr0Var, new Function0(this) { // from class: mb1
            public final /* synthetic */ nb1 b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                ArrayList arrayList;
                KSerializer<?>[] kSerializerArr;
                byte b3 = b2;
                nb1 nb1Var = this.b;
                switch (b3) {
                    case 0:
                        al0 al0Var2 = nb1Var.b;
                        return al0Var2 != null ? new KSerializer[]{al0Var2.a} : ob1.EMPTY_SERIALIZER_ARRAY;
                    case 1:
                        if (nb1Var.b == null || (kSerializerArr = ob1.EMPTY_SERIALIZER_ARRAY) == null) {
                            arrayList = null;
                        } else {
                            arrayList = new ArrayList(kSerializerArr.length);
                            for (KSerializer<?> kSerializer : kSerializerArr) {
                                arrayList.add(kSerializer.getDescriptor());
                            }
                        }
                        return px2.f(arrayList);
                    default:
                        return Integer.valueOf(pw2.e(nb1Var, (SerialDescriptor[]) nb1Var.j.getValue()));
                }
            }
        });
        final byte b3 = 2;
        this.k = nr2.f(dr0Var, new Function0(this) { // from class: mb1
            public final /* synthetic */ nb1 b;

            {
                this.b = this;
            }

            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                ArrayList arrayList;
                KSerializer<?>[] kSerializerArr;
                byte b4 = b3;
                nb1 nb1Var = this.b;
                switch (b4) {
                    case 0:
                        al0 al0Var2 = nb1Var.b;
                        return al0Var2 != null ? new KSerializer[]{al0Var2.a} : ob1.EMPTY_SERIALIZER_ARRAY;
                    case 1:
                        if (nb1Var.b == null || (kSerializerArr = ob1.EMPTY_SERIALIZER_ARRAY) == null) {
                            arrayList = null;
                        } else {
                            arrayList = new ArrayList(kSerializerArr.length);
                            for (KSerializer<?> kSerializer : kSerializerArr) {
                                arrayList.add(kSerializer.getDescriptor());
                            }
                        }
                        return px2.f(arrayList);
                    default:
                        return Integer.valueOf(pw2.e(nb1Var, (SerialDescriptor[]) nb1Var.j.getValue()));
                }
            }
        });
    }

    @Override // defpackage.qi
    public final Set a() {
        return this.h.keySet();
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getAnnotations() {
        return y40.INSTANCE;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final List getElementAnnotations(int i) {
        List list = this.f[i];
        return list == null ? y40.INSTANCE : list;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public SerialDescriptor getElementDescriptor(int i) {
        return ((KSerializer[]) this.i.getValue())[i].getDescriptor();
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementIndex(String str) {
        str.getClass();
        Integer num = (Integer) this.h.get(str);
        if (num != null) {
            return num.intValue();
        }
        return -3;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getElementName(int i) {
        return this.e[i];
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final int getElementsCount() {
        return this.c;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public SerialKind getKind() {
        return cz1.INSTANCE;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final String getSerialName() {
        return this.a;
    }

    public int hashCode() {
        return ((Number) this.k.getValue()).intValue();
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isElementOptional(int i) {
        return this.g[i];
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public boolean isInline() {
        return false;
    }

    @Override // kotlinx.serialization.descriptors.SerialDescriptor
    public final boolean isNullable() {
        return false;
    }

    public String toString() {
        return pw2.o(this);
    }
}
