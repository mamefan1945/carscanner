package defpackage;

import androidx.navigationevent.NavigationEventDispatcher;
import androidx.navigationevent.NavigationEventHandler;
import androidx.navigationevent.NavigationEventHistory;
import androidx.navigationevent.NavigationEventInput;
import androidx.navigationevent.a;
import java.util.ArrayList;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x41 {
    public final xx1 a;
    public final cj1 b;
    public final xx1 c;
    public final cj1 d;
    public final cb e;
    public final cb f;
    public NavigationEventHandler g;
    public int h;
    public NavigationEventInput i;
    public final i21 j;
    public final i21 k;
    public final i21 l;
    public boolean m;
    public boolean n;
    public boolean o;

    public x41() {
        xx1 xx1VarA = ia3.a(a.INSTANCE);
        this.a = xx1VarA;
        this.b = new cj1(xx1VarA);
        xx1 xx1VarA2 = ia3.a(new NavigationEventHistory());
        this.c = xx1VarA2;
        this.d = new cj1(xx1VarA2);
        this.e = new cb();
        this.f = new cb();
        this.j = q91.a();
        this.k = q91.a();
        this.l = q91.a();
    }

    public final void a(NavigationEventDispatcher navigationEventDispatcher, NavigationEventInput navigationEventInput, int i) {
        i21 i21Var;
        boolean z;
        if (navigationEventInput.a != null) {
            StringBuilder sb = new StringBuilder("Input '");
            sb.append(navigationEventInput);
            NavigationEventDispatcher navigationEventDispatcher2 = navigationEventInput.a;
            sb.append("' is already added to dispatcher ");
            sb.append(navigationEventDispatcher2);
            sb.append('.');
            throw new IllegalArgumentException(sb.toString().toString());
        }
        if (i != 0) {
            i21Var = i != 1 ? this.j : this.k;
        } else {
            i21Var = this.l;
        }
        i21Var.f(navigationEventInput);
        navigationEventInput.a = navigationEventDispatcher;
        navigationEventInput.onAdded(navigationEventDispatcher);
        NavigationEventHistory navigationEventHistory = (NavigationEventHistory) this.d.a.getValue();
        navigationEventHistory.getClass();
        navigationEventInput.onHistoryChanged(navigationEventHistory);
        if (i != 0) {
            z = i != 1 ? this.o : this.m;
        } else {
            z = this.n;
        }
        navigationEventInput.onHasEnabledHandlersChanged(z);
    }

    public final void b() {
        boolean z;
        boolean z2;
        cb cbVar = this.e;
        if (cbVar.isEmpty()) {
            z = false;
        } else {
            Iterator it = cbVar.iterator();
            while (true) {
                if (it.hasNext()) {
                    NavigationEventHandler navigationEventHandler = (NavigationEventHandler) it.next();
                    if (navigationEventHandler.isBackEnabled() || navigationEventHandler.isForwardEnabled()) {
                        z = true;
                    }
                } else {
                    z = false;
                }
            }
        }
        cb cbVar2 = this.f;
        if (cbVar2.isEmpty()) {
            z2 = false;
        } else {
            Iterator it2 = cbVar2.iterator();
            while (true) {
                if (it2.hasNext()) {
                    NavigationEventHandler navigationEventHandler2 = (NavigationEventHandler) it2.next();
                    if (navigationEventHandler2.isBackEnabled() || navigationEventHandler2.isForwardEnabled()) {
                        z2 = true;
                    }
                } else {
                    z2 = false;
                }
            }
        }
        boolean z3 = z || z2;
        boolean z4 = this.n != z;
        boolean z5 = this.m != z2;
        boolean z6 = this.o != z3;
        if (z4) {
            i21 i21Var = this.l;
            Object[] objArr = i21Var.elements;
            long[] jArr = i21Var.nodes;
            int i = i21Var.tail;
            while (i != Integer.MAX_VALUE) {
                int i2 = (int) ((jArr[i] >> 31) & hv1.NodeLinkMask);
                ((NavigationEventInput) objArr[i]).onHasEnabledHandlersChanged(z);
                i = i2;
            }
        }
        if (z5) {
            i21 i21Var2 = this.k;
            Object[] objArr2 = i21Var2.elements;
            long[] jArr2 = i21Var2.nodes;
            int i3 = i21Var2.tail;
            while (i3 != Integer.MAX_VALUE) {
                int i4 = (int) ((jArr2[i3] >> 31) & hv1.NodeLinkMask);
                ((NavigationEventInput) objArr2[i3]).onHasEnabledHandlersChanged(z2);
                i3 = i4;
            }
        }
        if (z6) {
            i21 i21Var3 = this.j;
            Object[] objArr3 = i21Var3.elements;
            long[] jArr3 = i21Var3.nodes;
            int i5 = i21Var3.tail;
            while (i5 != Integer.MAX_VALUE) {
                int i6 = (int) ((jArr3[i5] >> 31) & hv1.NodeLinkMask);
                ((NavigationEventInput) objArr3[i5]).onHasEnabledHandlersChanged(z3);
                i5 = i6;
            }
        }
        this.n = z;
        this.m = z2;
        this.o = z3;
        NavigationEventHandler navigationEventHandlerC = this.g;
        if (navigationEventHandlerC == null) {
            navigationEventHandlerC = c(0);
        }
        d(navigationEventHandlerC);
    }

    public final NavigationEventHandler c(int i) {
        Object next;
        Object next2;
        NavigationEventHandler navigationEventHandler;
        Object next3;
        cb cbVar = this.f;
        cb cbVar2 = this.e;
        Object obj = null;
        if (i == -1) {
            Iterator it = cbVar2.iterator();
            do {
                if (!it.hasNext()) {
                    next = null;
                    break;
                }
                next = it.next();
            } while (!((NavigationEventHandler) next).isBackEnabled());
            NavigationEventHandler navigationEventHandler2 = (NavigationEventHandler) next;
            if (navigationEventHandler2 != null) {
                return navigationEventHandler2;
            }
            for (Object obj2 : cbVar) {
                if (((NavigationEventHandler) obj2).isBackEnabled()) {
                    obj = obj2;
                    break;
                }
            }
            return (NavigationEventHandler) obj;
        }
        if (i != 0) {
            if (i != 1) {
                throw new IllegalStateException(("Unsupported direction: '" + i + "'.").toString());
            }
            Iterator it2 = cbVar2.iterator();
            do {
                if (!it2.hasNext()) {
                    next3 = null;
                    break;
                }
                next3 = it2.next();
            } while (!((NavigationEventHandler) next3).isForwardEnabled());
            NavigationEventHandler navigationEventHandler3 = (NavigationEventHandler) next3;
            if (navigationEventHandler3 != null) {
                return navigationEventHandler3;
            }
            for (Object obj3 : cbVar) {
                if (((NavigationEventHandler) obj3).isForwardEnabled()) {
                    obj = obj3;
                    break;
                }
            }
            return (NavigationEventHandler) obj;
        }
        Iterator it3 = cbVar2.iterator();
        do {
            if (!it3.hasNext()) {
                next2 = null;
                break;
            }
            next2 = it3.next();
            navigationEventHandler = (NavigationEventHandler) next2;
            if (navigationEventHandler.isBackEnabled()) {
                break;
            }
        } while (!navigationEventHandler.isForwardEnabled());
        NavigationEventHandler navigationEventHandler4 = (NavigationEventHandler) next2;
        if (navigationEventHandler4 != null) {
            return navigationEventHandler4;
        }
        for (Object obj4 : cbVar) {
            NavigationEventHandler navigationEventHandler5 = (NavigationEventHandler) obj4;
            if (navigationEventHandler5.isBackEnabled() || navigationEventHandler5.isForwardEnabled()) {
                obj = obj4;
                break;
            }
        }
        return (NavigationEventHandler) obj;
    }

    public final void d(NavigationEventHandler navigationEventHandler) {
        NavigationEventHistory navigationEventHistory;
        NavigationEventHandler navigationEventHandlerC = this.g;
        if (navigationEventHandlerC == null) {
            navigationEventHandlerC = c(0);
        }
        if (im0.c(navigationEventHandlerC, navigationEventHandler)) {
            if (navigationEventHandlerC == null) {
                navigationEventHistory = new NavigationEventHistory();
            } else {
                ArrayList arrayList = new ArrayList();
                for (NavigationEventHandler navigationEventHandler2 : this.e) {
                    if (navigationEventHandler2.isBackEnabled() && !navigationEventHandler2.getBackInfo().isEmpty()) {
                        arrayList.addAll(navigationEventHandler2.getBackInfo());
                    }
                }
                for (NavigationEventHandler navigationEventHandler3 : this.f) {
                    if (navigationEventHandler3.isBackEnabled() && !navigationEventHandler3.getBackInfo().isEmpty()) {
                        arrayList.addAll(navigationEventHandler3.getBackInfo());
                    }
                }
                navigationEventHistory = new NavigationEventHistory(navigationEventHandlerC.getCurrentInfo(), arrayList, navigationEventHandlerC.getForwardInfo());
            }
            xx1 xx1Var = this.c;
            if (im0.c((NavigationEventHistory) xx1Var.getValue(), navigationEventHistory)) {
                return;
            }
            xx1Var.f(null, navigationEventHistory);
            i21 i21Var = this.l;
            Object[] objArr = i21Var.elements;
            long[] jArr = i21Var.nodes;
            int i = i21Var.tail;
            while (i != Integer.MAX_VALUE) {
                int i2 = (int) (hv1.NodeLinkMask & (jArr[i] >> 31));
                NavigationEventInput navigationEventInput = (NavigationEventInput) objArr[i];
                navigationEventInput.getClass();
                navigationEventInput.onHistoryChanged(navigationEventHistory);
                i = i2;
            }
            i21 i21Var2 = this.k;
            Object[] objArr2 = i21Var2.elements;
            long[] jArr2 = i21Var2.nodes;
            int i3 = i21Var2.tail;
            while (i3 != Integer.MAX_VALUE) {
                int i4 = (int) ((jArr2[i3] >> 31) & hv1.NodeLinkMask);
                NavigationEventInput navigationEventInput2 = (NavigationEventInput) objArr2[i3];
                navigationEventInput2.getClass();
                navigationEventInput2.onHistoryChanged(navigationEventHistory);
                i3 = i4;
            }
            i21 i21Var3 = this.j;
            Object[] objArr3 = i21Var3.elements;
            long[] jArr3 = i21Var3.nodes;
            int i5 = i21Var3.tail;
            while (i5 != Integer.MAX_VALUE) {
                int i6 = (int) ((jArr3[i5] >> 31) & hv1.NodeLinkMask);
                NavigationEventInput navigationEventInput3 = (NavigationEventInput) objArr3[i5];
                navigationEventInput3.getClass();
                navigationEventInput3.onHistoryChanged(navigationEventHistory);
                i5 = i6;
            }
        }
    }
}
