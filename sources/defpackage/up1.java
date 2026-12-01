package defpackage;

import java.util.Iterator;
import java.util.List;
import java.util.NoSuchElementException;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class up1 implements Function2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ up1(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0032  */
    /* JADX WARN: Code duplicated, block: B:33:0x0092 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:34:0x0094 A[LOOP:0: B:23:0x0064->B:34:0x0094, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:47:0x00c5 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:48:0x00c7 A[LOOP:2: B:37:0x009a->B:48:0x00c7, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:56:0x00fd  */
    /* JADX WARN: Code duplicated, block: B:66:0x0111 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:69:0x0118  */
    /* JADX WARN: Code duplicated, block: B:75:0x0032 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:76:0x0088 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:80:0x00bb A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:81:0x0032 A[SYNTHETIC] */
    /* JADX WARN: Instruction removed from duplicated block: B:69:0x0118, please report this as an issue */
    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        Object next;
        String str;
        z91 z91Var;
        String str2;
        Object next2;
        String str3;
        String str4;
        byte b = this.a;
        Object obj3 = this.b;
        fn0 fn0Var = null;
        switch (b) {
            case 0:
                int iIntValue = ((Integer) obj).intValue();
                g gVar = (g) obj2;
                CoroutineContext.Key key = gVar.getKey();
                g gVar2 = ((rp1) obj3).collectContext.get(key);
                if (key == fn0.Key) {
                    fn0 fn0Var2 = (fn0) gVar2;
                    fn0 parent = (fn0) gVar;
                    while (parent != null) {
                        if (parent != fn0Var2 && (parent instanceof er1)) {
                            yl ylVar = (yl) qb.a.getObjectVolatile((er1) parent, pn0.a);
                            parent = ylVar != null ? ylVar.getParent() : null;
                        } else {
                            fn0Var = parent;
                            if (fn0Var == fn0Var2) {
                                throw new IllegalStateException(("Flow invariant is violated:\n\t\tEmission from another coroutine is detected.\n\t\tChild of " + fn0Var + ", expected child of " + fn0Var2 + ".\n\t\tFlowCollector is not thread-safe and concurrent emissions are prohibited.\n\t\tTo mitigate this restriction please use 'channelFlow' builder instead of 'flow'").toString());
                            }
                            if (fn0Var2 != null) {
                                iIntValue++;
                            }
                        }
                    }
                    if (fn0Var == fn0Var2) {
                        throw new IllegalStateException(("Flow invariant is violated:\n\t\tEmission from another coroutine is detected.\n\t\tChild of " + fn0Var + ", expected child of " + fn0Var2 + ".\n\t\tFlowCollector is not thread-safe and concurrent emissions are prohibited.\n\t\tTo mitigate this restriction please use 'channelFlow' builder instead of 'flow'").toString());
                    }
                    if (fn0Var2 != null) {
                        iIntValue++;
                    }
                } else if (gVar != gVar2) {
                    iIntValue = Integer.MIN_VALUE;
                } else {
                    iIntValue++;
                }
                return Integer.valueOf(iIntValue);
            default:
                List list = (List) obj3;
                CharSequence charSequence = (CharSequence) obj;
                int iIntValue2 = ((Integer) obj2).intValue();
                charSequence.getClass();
                if (list.size() == 1) {
                    int size = list.size();
                    if (size == 0) {
                        throw new NoSuchElementException("List is empty.");
                    }
                    if (size != 1) {
                        jj1.h("List has more than one element.");
                        return null;
                    }
                    String str5 = (String) list.get(0);
                    int iV = ty1.v(iIntValue2, 4, charSequence, str5, false);
                    if (iV < 0) {
                        z91Var = null;
                    } else {
                        z91Var = new z91(Integer.valueOf(iV), str5);
                    }
                } else {
                    if (iIntValue2 < 0) {
                        iIntValue2 = 0;
                    }
                    boolean z = charSequence instanceof String;
                    int i = new dm0(iIntValue2, charSequence.length(), 1).b;
                    if (z) {
                        if (iIntValue2 > i) {
                            z91Var = null;
                        } else {
                            while (true) {
                                Iterator it = list.iterator();
                                do {
                                    if (it.hasNext()) {
                                        next2 = it.next();
                                        str4 = (String) next2;
                                    } else {
                                        next2 = null;
                                    }
                                    str3 = (String) next2;
                                    if (str3 != null) {
                                        z91Var = new z91(Integer.valueOf(iIntValue2), str3);
                                    } else if (iIntValue2 != i) {
                                        iIntValue2++;
                                    }
                                } while (!str4.regionMatches(0, (String) charSequence, iIntValue2, str4.length()));
                                str3 = (String) next2;
                                if (str3 != null) {
                                    z91Var = new z91(Integer.valueOf(iIntValue2), str3);
                                } else if (iIntValue2 != i) {
                                    iIntValue2++;
                                }
                            }
                            z91Var = null;
                        }
                    } else if (iIntValue2 > i) {
                        z91Var = null;
                    } else {
                        while (true) {
                            Iterator it2 = list.iterator();
                            do {
                                if (it2.hasNext()) {
                                    next = it2.next();
                                    str2 = (String) next;
                                } else {
                                    next = null;
                                }
                                str = (String) next;
                                if (str != null) {
                                    z91Var = new z91(Integer.valueOf(iIntValue2), str);
                                } else if (iIntValue2 != i) {
                                    iIntValue2++;
                                } else {
                                    z91Var = null;
                                }
                            } while (!ty1.A(iIntValue2, str2.length(), charSequence, str2, false));
                            str = (String) next;
                            if (str != null) {
                                z91Var = new z91(Integer.valueOf(iIntValue2), str);
                            } else if (iIntValue2 != i) {
                                iIntValue2++;
                            } else {
                                z91Var = null;
                            }
                        }
                    }
                }
                if (z91Var != null) {
                    return new z91(z91Var.a, Integer.valueOf(((String) z91Var.b).length()));
                }
                return null;
        }
    }
}
