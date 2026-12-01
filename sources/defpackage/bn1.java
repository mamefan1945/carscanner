package defpackage;

import androidx.navigation.NavType;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import kotlinx.serialization.KSerializer;
import kotlinx.serialization.SerializationStrategy;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bn1 extends pw2 {
    public final KSerializer g;
    public final LinkedHashMap h;
    public final zs1 i = ft1.a;
    public final LinkedHashMap j = new LinkedHashMap();
    public int k = -1;

    public bn1(KSerializer kSerializer, LinkedHashMap linkedHashMap) {
        this.g = kSerializer;
        this.h = linkedHashMap;
    }

    /* JADX WARN: Code duplicated, block: B:61:0x014d  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v10, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v11, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v13, types: [y40] */
    /* JADX WARN: Type inference failed for: r1v14, types: [java.lang.Iterable] */
    /* JADX WARN: Type inference failed for: r1v16, types: [java.util.List] */
    /* JADX WARN: Type inference failed for: r1v17, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v18, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v19, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v20, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v21 */
    /* JADX WARN: Type inference failed for: r1v22, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v23, types: [y40] */
    /* JADX WARN: Type inference failed for: r1v24, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v4, types: [java.util.List] */
    /* JADX WARN: Type inference failed for: r1v5, types: [java.lang.Object] */
    /* JADX WARN: Type inference failed for: r1v8, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r1v9, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r7v12, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v16, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v19, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v20, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r7v24, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v27, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v31, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v33 */
    /* JADX WARN: Type inference failed for: r7v35, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v5, types: [y40] */
    /* JADX WARN: Type inference failed for: r7v9, types: [y40] */
    public final void B(Object obj) {
        ?? H;
        ?? arrayList;
        List listK;
        List listH;
        ?? H2;
        List listI;
        String elementName = this.g.getDescriptor().getElementName(this.k);
        NavType navType = (NavType) this.h.get(elementName);
        if (navType == null) {
            throw new IllegalStateException(b2.q("Cannot find NavType for argument ", elementName, ". Please provide NavType through typeMap.").toString());
        }
        if (navType instanceof wf) {
            int i = 0;
            switch (((wf) navType).b) {
                case 0:
                    boolean[] zArr = (boolean[]) obj;
                    if (zArr == null || (listK = nb.K(zArr)) == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(listK, 10));
                        Iterator it = listK.iterator();
                        while (it.hasNext()) {
                            H.add(String.valueOf(((Boolean) it.next()).booleanValue()));
                        }
                    }
                    break;
                case 1:
                    List list = (List) obj;
                    if (list == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(list, 10));
                        Iterator it2 = list.iterator();
                        while (it2.hasNext()) {
                            H.add(String.valueOf(((Boolean) it2.next()).booleanValue()));
                        }
                    }
                    break;
                case 2:
                    float[] fArr = (float[]) obj;
                    if (fArr == null || (listH = nb.H(fArr)) == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(listH, 10));
                        Iterator it3 = listH.iterator();
                        while (it3.hasNext()) {
                            H.add(String.valueOf(((Number) it3.next()).floatValue()));
                        }
                    }
                    break;
                case 3:
                    List list2 = (List) obj;
                    if (list2 == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(list2, 10));
                        Iterator it4 = list2.iterator();
                        while (it4.hasNext()) {
                            H.add(String.valueOf(((Number) it4.next()).floatValue()));
                        }
                    }
                    break;
                case 4:
                    int[] iArr = (int[]) obj;
                    if (iArr == null) {
                        arrayList = y40.INSTANCE;
                    } else {
                        int length = iArr.length;
                        if (length == 0) {
                            H2 = y40.INSTANCE;
                        } else if (length != 1) {
                            H2 = new ArrayList(iArr.length);
                            int length2 = iArr.length;
                            while (i < length2) {
                                H2.add(Integer.valueOf(iArr[i]));
                                i++;
                            }
                        } else {
                            H2 = vo.h(Integer.valueOf(iArr[0]));
                        }
                        if (H2 != 0) {
                            arrayList = new ArrayList(wo.z(H2, 10));
                            Iterator it5 = H2.iterator();
                            while (it5.hasNext()) {
                                arrayList.add(String.valueOf(((Number) it5.next()).intValue()));
                            }
                        } else {
                            arrayList = y40.INSTANCE;
                        }
                    }
                    H = arrayList;
                    break;
                case 5:
                    List list3 = (List) obj;
                    if (list3 == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(list3, 10));
                        Iterator it6 = list3.iterator();
                        while (it6.hasNext()) {
                            H.add(String.valueOf(((Number) it6.next()).intValue()));
                        }
                    }
                    break;
                case 6:
                    long[] jArr = (long[]) obj;
                    if (jArr == null || (listI = nb.I(jArr)) == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(listI, 10));
                        Iterator it7 = listI.iterator();
                        while (it7.hasNext()) {
                            H.add(String.valueOf(((Number) it7.next()).longValue()));
                        }
                    }
                    break;
                case 7:
                    List list4 = (List) obj;
                    if (list4 == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(wo.z(list4, 10));
                        Iterator it8 = list4.iterator();
                        while (it8.hasNext()) {
                            H.add(String.valueOf(((Number) it8.next()).longValue()));
                        }
                    }
                    break;
                case 8:
                    String[] strArr = (String[]) obj;
                    if (strArr == null) {
                        arrayList = y40.INSTANCE;
                        H = arrayList;
                    } else {
                        H = new ArrayList(strArr.length);
                        int length3 = strArr.length;
                        while (i < length3) {
                            H.add(l41.a(l41.INSTANCE, strArr[i]));
                            i++;
                        }
                    }
                    break;
                default:
                    List list5 = (List) obj;
                    if (list5 == null) {
                        H = y40.INSTANCE;
                    } else {
                        H = new ArrayList(wo.z(list5, 10));
                        Iterator it9 = list5.iterator();
                        while (it9.hasNext()) {
                            H.add(l41.a(l41.INSTANCE, (String) it9.next()));
                        }
                    }
                    break;
            }
        } else {
            H = vo.h(navType.serializeAsValue(obj));
        }
        this.j.put(elementName, H);
    }

    @Override // defpackage.pw2
    public final void b(SerialDescriptor serialDescriptor, int i) {
        this.k = i;
    }

    @Override // defpackage.pw2
    public final void c(Object obj) {
        B(obj);
    }

    @Override // defpackage.pw2, kotlinx.serialization.encoding.Encoder
    public final Encoder encodeInline(SerialDescriptor serialDescriptor) {
        serialDescriptor.getClass();
        if (im0.c(serialDescriptor.getKind(), cz1.INSTANCE) && serialDescriptor.isInline() && serialDescriptor.getElementsCount() == 1) {
            this.k = 0;
        }
        return this;
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public final void encodeNull() {
        B(null);
    }

    @Override // defpackage.pw2, kotlinx.serialization.encoding.Encoder
    public final void encodeSerializableValue(SerializationStrategy serializationStrategy, Object obj) {
        serializationStrategy.getClass();
        B(obj);
    }

    @Override // kotlinx.serialization.encoding.Encoder, kotlinx.serialization.encoding.CompositeEncoder
    public final et1 getSerializersModule() {
        return this.i;
    }
}
