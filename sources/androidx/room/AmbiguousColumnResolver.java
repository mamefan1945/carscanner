package androidx.room;

import androidx.room.AmbiguousColumnResolver;
import defpackage.b2;
import defpackage.gt1;
import defpackage.gw;
import defpackage.h6;
import defpackage.hf0;
import defpackage.i6;
import defpackage.im0;
import defpackage.j6;
import defpackage.l02;
import defpackage.l6;
import defpackage.my1;
import defpackage.ns0;
import defpackage.oj1;
import defpackage.os0;
import defpackage.ps0;
import defpackage.uo;
import defpackage.vo;
import defpackage.wo;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;
import java.util.Locale;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AmbiguousColumnResolver {
    public static final AmbiguousColumnResolver INSTANCE = new AmbiguousColumnResolver();

    private AmbiguousColumnResolver() {
    }

    public static void a(ArrayList arrayList, ArrayList arrayList2, int i, Function1 function1) {
        if (i == arrayList.size()) {
            function1.invoke(uo.X(arrayList2));
            return;
        }
        Iterator it = ((Iterable) arrayList.get(i)).iterator();
        while (it.hasNext()) {
            arrayList2.add(it.next());
            INSTANCE.getClass();
            a(arrayList, arrayList2, i + 1, function1);
            arrayList2.remove(arrayList2.size() - 1);
        }
    }

    public static final int[][] resolve(String[] strArr, String[][] strArr2) {
        strArr.getClass();
        strArr2.getClass();
        int length = strArr.length;
        int i = 0;
        for (int i2 = 0; i2 < length; i2++) {
            String strSubstring = strArr[i2];
            if (strSubstring.charAt(0) == '`' && strSubstring.charAt(strSubstring.length() - 1) == '`') {
                strSubstring = strSubstring.substring(1, strSubstring.length() - 1);
            }
            String lowerCase = strSubstring.toLowerCase(Locale.ROOT);
            lowerCase.getClass();
            strArr[i2] = lowerCase;
        }
        int length2 = strArr2.length;
        for (int i3 = 0; i3 < length2; i3++) {
            int length3 = strArr2[i3].length;
            for (int i4 = 0; i4 < length3; i4++) {
                String[] strArr3 = strArr2[i3];
                String lowerCase2 = strArr3[i4].toLowerCase(Locale.ROOT);
                lowerCase2.getClass();
                strArr3[i4] = lowerCase2;
            }
        }
        gt1 gt1Var = new gt1();
        for (String[] strArr4 : strArr2) {
            strArr4.getClass();
            List listAsList = Arrays.asList(strArr4);
            listAsList.getClass();
            gt1Var.addAll(listAsList);
        }
        gt1 gt1VarA = gw.a(gt1Var);
        ps0 ps0VarF = vo.f();
        int length4 = strArr.length;
        int i5 = 0;
        int i6 = 0;
        while (i5 < length4) {
            String str = strArr[i5];
            int i7 = i6 + 1;
            if (gt1VarA.a.containsKey(str)) {
                ps0VarF.add(new j6(str, i6));
            }
            i5++;
            i6 = i7;
        }
        ps0 ps0VarB = vo.b(ps0VarF);
        int length5 = strArr2.length;
        final ArrayList arrayList = new ArrayList(length5);
        for (int i8 = 0; i8 < length5; i8++) {
            arrayList.add(new ArrayList());
        }
        int length6 = strArr2.length;
        int i9 = 0;
        final int i10 = 0;
        while (i9 < length6) {
            final String[] strArr5 = strArr2[i9];
            int i11 = i10 + 1;
            AmbiguousColumnResolver ambiguousColumnResolver = INSTANCE;
            hf0 hf0Var = new hf0() { // from class: g6
                @Override // defpackage.hf0
                public final Object c(Object obj, Object obj2, Object obj3) {
                    Object next;
                    int iIntValue = ((Integer) obj).intValue();
                    int iIntValue2 = ((Integer) obj2).intValue();
                    List list = (List) obj3;
                    AmbiguousColumnResolver ambiguousColumnResolver2 = AmbiguousColumnResolver.INSTANCE;
                    list.getClass();
                    String[] strArr6 = strArr5;
                    ArrayList arrayList2 = new ArrayList(strArr6.length);
                    for (String str2 : strArr6) {
                        Iterator it = list.iterator();
                        do {
                            if (!it.hasNext()) {
                                next = null;
                                break;
                            }
                            next = it.next();
                        } while (!im0.c(str2, ((j6) next).a));
                        j6 j6Var = (j6) next;
                        if (j6Var == null) {
                            return w82.INSTANCE;
                        }
                        arrayList2.add(Integer.valueOf(j6Var.b));
                    }
                    ((List) arrayList.get(i10)).add(new i6(new dm0(iIntValue, iIntValue2 - 1, 1), arrayList2));
                    return w82.INSTANCE;
                }
            };
            ambiguousColumnResolver.getClass();
            int length7 = strArr5.length;
            int i12 = i;
            int iHashCode = i12;
            while (i12 < length7) {
                iHashCode += strArr5[i12].hashCode();
                i12++;
            }
            int length8 = strArr5.length;
            ListIterator listIterator = ((os0) ps0VarB.subList(i, length8)).listIterator(i);
            int iHashCode2 = i;
            while (true) {
                ns0 ns0Var = (ns0) listIterator;
                if (!ns0Var.hasNext()) {
                    break;
                }
                iHashCode2 += ((j6) ns0Var.next()).a.hashCode();
            }
            int i13 = i;
            while (true) {
                if (iHashCode == iHashCode2) {
                    hf0Var.c(Integer.valueOf(i13), Integer.valueOf(length8), ps0VarB.subList(i13, length8));
                }
                int i14 = i13 + 1;
                int i15 = length8 + 1;
                if (i15 > ps0VarB.d()) {
                    break;
                }
                iHashCode2 = (iHashCode2 - ((j6) ps0VarB.get(i13)).a.hashCode()) + ((j6) ps0VarB.get(length8)).a.hashCode();
                i13 = i14;
                length8 = i15;
            }
            if (((List) arrayList.get(i10)).isEmpty()) {
                ArrayList arrayList2 = new ArrayList(strArr5.length);
                for (String str2 : strArr5) {
                    ps0 ps0VarF2 = vo.f();
                    ListIterator listIterator2 = ps0VarB.listIterator(0);
                    while (true) {
                        ns0 ns0Var2 = (ns0) listIterator2;
                        if (!ns0Var2.hasNext()) {
                            break;
                        }
                        j6 j6Var = (j6) ns0Var2.next();
                        if (im0.c(str2, j6Var.a)) {
                            ps0VarF2.add(Integer.valueOf(j6Var.b));
                        }
                    }
                    ps0 ps0VarB2 = vo.b(ps0VarF2);
                    if (ps0VarB2.isEmpty()) {
                        throw new IllegalStateException(b2.q("Column ", str2, " not found in result").toString());
                    }
                    arrayList2.add(ps0VarB2);
                }
                AmbiguousColumnResolver ambiguousColumnResolver2 = INSTANCE;
                l02 l02Var = new l02(arrayList, i10, (byte) 4);
                ArrayList arrayList3 = new ArrayList();
                ambiguousColumnResolver2.getClass();
                a(arrayList2, arrayList3, 0, l02Var);
            }
            i9++;
            i10 = i11;
            i = 0;
        }
        if (!arrayList.isEmpty()) {
            int size = arrayList.size();
            int i16 = 0;
            while (i16 < size) {
                Object obj = arrayList.get(i16);
                i16++;
                if (((List) obj).isEmpty()) {
                    my1.k("Failed to find matches for all mappings");
                    return null;
                }
            }
        }
        oj1 oj1Var = new oj1();
        l6.Companion.getClass();
        oj1Var.element = l6.d;
        AmbiguousColumnResolver ambiguousColumnResolver3 = INSTANCE;
        h6 h6Var = new h6(oj1Var, (byte) 0);
        ArrayList arrayList4 = new ArrayList();
        ambiguousColumnResolver3.getClass();
        a(arrayList, arrayList4, 0, h6Var);
        List list = ((l6) oj1Var.element).a;
        ArrayList arrayList5 = new ArrayList(wo.z(list, 10));
        Iterator it = list.iterator();
        while (it.hasNext()) {
            arrayList5.add(uo.W(((i6) it.next()).b));
        }
        return (int[][]) arrayList5.toArray(new int[0][]);
    }

    public static final int[][] resolve(List<String> list, String[][] strArr) {
        list.getClass();
        strArr.getClass();
        return resolve((String[]) list.toArray(new String[0]), strArr);
    }
}
