package androidx.lifecycle;

import androidx.arch.core.executor.ArchTaskExecutor;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleObserver;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LifecycleRegistry;
import androidx.lifecycle.l;
import androidx.lifecycle.o;
import defpackage.ao;
import defpackage.ap;
import defpackage.b2;
import defpackage.bx;
import defpackage.cj1;
import defpackage.ia3;
import defpackage.j21;
import defpackage.jj1;
import defpackage.k11;
import defpackage.my1;
import defpackage.qw;
import defpackage.w80;
import defpackage.xr0;
import defpackage.xx1;
import defpackage.zr0;
import java.lang.ref.WeakReference;
import java.lang.reflect.Constructor;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.NoSuchElementException;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LifecycleRegistry extends Lifecycle {
    public static final xr0 Companion = new xr0();
    public final boolean b;
    public ao c;
    public final k11 d;
    public int e;
    public boolean f;
    public boolean g;
    public final ArrayList h;
    public Lifecycle.State i;
    public final xx1 j;

    private LifecycleRegistry(LifecycleOwner lifecycleOwner, boolean z) {
        this.b = z;
        this.c = new ao((byte) 4);
        this.d = new k11(lifecycleOwner);
        this.h = new ArrayList();
        Lifecycle.State state = Lifecycle.State.INITIALIZED;
        this.i = state;
        this.j = ia3.a(state);
    }

    public static final LifecycleRegistry createUnsafe(LifecycleOwner lifecycleOwner) {
        Companion.getClass();
        lifecycleOwner.getClass();
        return new LifecycleRegistry(lifecycleOwner, false, null);
    }

    public final Lifecycle.State a(LifecycleObserver lifecycleObserver) {
        ao aoVar = this.c;
        aoVar.getClass();
        w80 w80Var = (w80) ((j21) aoVar.b).b(lifecycleObserver);
        w80 w80Var2 = w80Var != null ? w80Var.d : null;
        Lifecycle.State state = w80Var2 != null ? w80Var2.b.a : null;
        ArrayList arrayList = this.h;
        Lifecycle.State state2 = arrayList.isEmpty() ? null : (Lifecycle.State) arrayList.get(arrayList.size() - 1);
        Lifecycle.State state3 = this.i;
        if (state == null || state.compareTo(state3) >= 0) {
            state = state3;
        }
        return (state2 == null || state2.compareTo(state) >= 0) ? state : state2;
    }

    @Override // androidx.lifecycle.Lifecycle
    public void addObserver(LifecycleObserver lifecycleObserver) {
        n rVar;
        LifecycleOwner lifecycleOwner;
        lifecycleObserver.getClass();
        b("addObserver");
        Lifecycle.State state = this.i;
        Lifecycle.State state2 = Lifecycle.State.DESTROYED;
        if (state != state2) {
            state2 = Lifecycle.State.INITIALIZED;
        }
        state2.getClass();
        o oVar = new o();
        oVar.a = state2;
        zr0 zr0Var = zr0.INSTANCE;
        boolean z = lifecycleObserver instanceof n;
        boolean z2 = lifecycleObserver instanceof bx;
        o oVar2 = null;
        if (z && z2) {
            rVar = new f((bx) lifecycleObserver, (n) lifecycleObserver);
        } else if (z2) {
            rVar = new f((bx) lifecycleObserver, null);
        } else if (z) {
            rVar = (n) lifecycleObserver;
        } else {
            Class<?> cls = lifecycleObserver.getClass();
            zr0 zr0Var2 = zr0.INSTANCE;
            zr0Var2.getClass();
            if (zr0.b(cls) == 2) {
                Object obj = zr0.b.get(cls);
                obj.getClass();
                List list = (List) obj;
                if (list.size() == 1) {
                    zr0.a((Constructor) list.get(0), lifecycleObserver);
                    throw null;
                }
                int size = list.size();
                g[] gVarArr = new g[size];
                if (size > 0) {
                    Constructor constructor = (Constructor) list.get(0);
                    zr0Var2.getClass();
                    zr0.a(constructor, lifecycleObserver);
                    throw null;
                }
                rVar = new d(gVarArr);
            } else {
                rVar = new r(lifecycleObserver);
            }
        }
        oVar.b = rVar;
        ao aoVar = this.c;
        aoVar.getClass();
        j21 j21Var = (j21) aoVar.b;
        w80 w80Var = (w80) j21Var.b(lifecycleObserver);
        if (w80Var != null) {
            oVar2 = w80Var.b;
        } else {
            w80 w80Var2 = new w80(lifecycleObserver, oVar);
            j21Var.f(lifecycleObserver, w80Var2);
            w80 w80Var3 = (w80) aoVar.d;
            if (w80Var3 == null) {
                aoVar.c = w80Var2;
                aoVar.d = w80Var2;
            } else {
                w80Var3.c = w80Var2;
                w80Var2.d = w80Var3;
                aoVar.d = w80Var2;
            }
        }
        if (oVar2 == null && (lifecycleOwner = (LifecycleOwner) ((WeakReference) this.d.b).get()) != null) {
            boolean z3 = this.e != 0 || this.f;
            Lifecycle.State stateA = a(lifecycleObserver);
            this.e++;
            while (oVar.a.compareTo(stateA) < 0) {
                ao aoVar2 = this.c;
                aoVar2.getClass();
                if (!((j21) aoVar2.b).a(lifecycleObserver)) {
                    break;
                }
                Lifecycle.State state3 = oVar.a;
                ArrayList arrayList = this.h;
                arrayList.add(state3);
                l lVar = Lifecycle.Event.Companion;
                Lifecycle.State state4 = oVar.a;
                lVar.getClass();
                Lifecycle.Event eventB = l.b(state4);
                if (eventB == null) {
                    jj1.c(oVar.a, "no event up from ");
                    return;
                } else {
                    oVar.a(lifecycleOwner, eventB);
                    ap.D(arrayList);
                    stateA = a(lifecycleObserver);
                }
            }
            if (!z3) {
                d();
            }
            this.e--;
        }
    }

    public final void b(String str) {
        if (this.b && !ArchTaskExecutor.getInstance().isMainThread()) {
            throw new IllegalStateException(b2.q("Method ", str, " must be called on the main thread").toString());
        }
    }

    public final void c(Lifecycle.State state) {
        if (this.i == state) {
            return;
        }
        LifecycleOwner lifecycleOwner = (LifecycleOwner) ((WeakReference) this.d.b).get();
        Lifecycle.State state2 = this.i;
        if (state2 == Lifecycle.State.INITIALIZED && state == Lifecycle.State.DESTROYED) {
            throw new IllegalStateException(("State must be at least '" + Lifecycle.State.CREATED + "' to be moved to '" + state + "' in component " + lifecycleOwner).toString());
        }
        Lifecycle.State state3 = Lifecycle.State.DESTROYED;
        if (state2 == state3 && state2 != state) {
            throw new IllegalStateException(("State is '" + state3 + "' and cannot be moved to `" + state + "` in component " + lifecycleOwner).toString());
        }
        this.i = state;
        if (this.f || this.e != 0) {
            this.g = true;
            return;
        }
        this.f = true;
        d();
        this.f = false;
        if (this.i == state3) {
            this.c = new ao((byte) 4);
        }
    }

    public final void d() {
        Object obj = ((WeakReference) this.d.b).get();
        if (obj == null) {
            my1.k("LifecycleOwner of this LifecycleRegistry is already garbage collected. It is too late to change lifecycle state.");
            return;
        }
        final LifecycleOwner lifecycleOwner = (LifecycleOwner) obj;
        while (true) {
            ao aoVar = this.c;
            final byte b = 0;
            if (((j21) aoVar.b)._size == 0) {
                break;
            }
            w80 w80Var = (w80) aoVar.c;
            if (w80Var == null) {
                throw new NoSuchElementException("Collection is empty.");
            }
            Lifecycle.State state = w80Var.b.a;
            w80 w80Var2 = (w80) aoVar.d;
            if (w80Var2 == null) {
                throw new NoSuchElementException("Collection is empty.");
            }
            Lifecycle.State state2 = w80Var2.b.a;
            if (state == state2 && this.i == state2) {
                break;
            }
            this.g = false;
            Lifecycle.State state3 = this.i;
            if (w80Var == null) {
                throw new NoSuchElementException("Collection is empty.");
            }
            if (state3.compareTo(state) < 0) {
                ao aoVar2 = this.c;
                Function1 function1 = new Function1(this) { // from class: wr0
                    public final /* synthetic */ LifecycleRegistry b;

                    {
                        this.b = this;
                    }

                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj2) {
                        byte b2 = b;
                        LifecycleOwner lifecycleOwner2 = lifecycleOwner;
                        LifecycleRegistry lifecycleRegistry = this.b;
                        Map.Entry entry = (Map.Entry) obj2;
                        switch (b2) {
                            case 0:
                                entry.getClass();
                                LifecycleObserver lifecycleObserver = (LifecycleObserver) entry.getKey();
                                o oVar = (o) entry.getValue();
                                while (true) {
                                    Lifecycle.State state4 = oVar.a;
                                    Lifecycle.State state5 = lifecycleRegistry.i;
                                    ArrayList arrayList = lifecycleRegistry.h;
                                    if (state4.compareTo(state5) > 0 && !lifecycleRegistry.g) {
                                        ao aoVar3 = lifecycleRegistry.c;
                                        aoVar3.getClass();
                                        lifecycleObserver.getClass();
                                        if (((j21) aoVar3.b).a(lifecycleObserver)) {
                                            l lVar = Lifecycle.Event.Companion;
                                            Lifecycle.State state6 = oVar.a;
                                            lVar.getClass();
                                            Lifecycle.Event eventA = l.a(state6);
                                            if (eventA == null) {
                                                oc1.a(oVar.a, "no event down from ");
                                                return null;
                                            }
                                            arrayList.add(eventA.getTargetState());
                                            oVar.a(lifecycleOwner2, eventA);
                                            ap.D(arrayList);
                                        }
                                    }
                                }
                                return w82.INSTANCE;
                            default:
                                entry.getClass();
                                LifecycleObserver lifecycleObserver2 = (LifecycleObserver) entry.getKey();
                                o oVar2 = (o) entry.getValue();
                                while (true) {
                                    Lifecycle.State state7 = oVar2.a;
                                    Lifecycle.State state8 = lifecycleRegistry.i;
                                    ArrayList arrayList2 = lifecycleRegistry.h;
                                    if (state7.compareTo(state8) < 0 && !lifecycleRegistry.g) {
                                        ao aoVar4 = lifecycleRegistry.c;
                                        aoVar4.getClass();
                                        lifecycleObserver2.getClass();
                                        if (((j21) aoVar4.b).a(lifecycleObserver2)) {
                                            arrayList2.add(oVar2.a);
                                            l lVar2 = Lifecycle.Event.Companion;
                                            Lifecycle.State state9 = oVar2.a;
                                            lVar2.getClass();
                                            Lifecycle.Event eventB = l.b(state9);
                                            if (eventB == null) {
                                                oc1.a(oVar2.a, "no event up from ");
                                                return null;
                                            }
                                            oVar2.a(lifecycleOwner2, eventB);
                                            ap.D(arrayList2);
                                        }
                                    }
                                }
                                return w82.INSTANCE;
                        }
                    }
                };
                aoVar2.getClass();
                for (w80 w80Var3 = (w80) aoVar2.d; w80Var3 != null; w80Var3 = w80Var3.d) {
                    if (!w80Var3.e) {
                        function1.invoke(w80Var3);
                    }
                }
            }
            w80 w80Var4 = (w80) this.c.d;
            if (!this.g && w80Var4 != null && this.i.compareTo(w80Var4.b.a) > 0) {
                ao aoVar3 = this.c;
                final byte b2 = 1;
                Function1 function2 = new Function1(this) { // from class: wr0
                    public final /* synthetic */ LifecycleRegistry b;

                    {
                        this.b = this;
                    }

                    @Override // kotlin.jvm.functions.Function1
                    public final Object invoke(Object obj2) {
                        byte b3 = b2;
                        LifecycleOwner lifecycleOwner2 = lifecycleOwner;
                        LifecycleRegistry lifecycleRegistry = this.b;
                        Map.Entry entry = (Map.Entry) obj2;
                        switch (b3) {
                            case 0:
                                entry.getClass();
                                LifecycleObserver lifecycleObserver = (LifecycleObserver) entry.getKey();
                                o oVar = (o) entry.getValue();
                                while (true) {
                                    Lifecycle.State state4 = oVar.a;
                                    Lifecycle.State state5 = lifecycleRegistry.i;
                                    ArrayList arrayList = lifecycleRegistry.h;
                                    if (state4.compareTo(state5) > 0 && !lifecycleRegistry.g) {
                                        ao aoVar4 = lifecycleRegistry.c;
                                        aoVar4.getClass();
                                        lifecycleObserver.getClass();
                                        if (((j21) aoVar4.b).a(lifecycleObserver)) {
                                            l lVar = Lifecycle.Event.Companion;
                                            Lifecycle.State state6 = oVar.a;
                                            lVar.getClass();
                                            Lifecycle.Event eventA = l.a(state6);
                                            if (eventA == null) {
                                                oc1.a(oVar.a, "no event down from ");
                                                return null;
                                            }
                                            arrayList.add(eventA.getTargetState());
                                            oVar.a(lifecycleOwner2, eventA);
                                            ap.D(arrayList);
                                        }
                                    }
                                }
                                return w82.INSTANCE;
                            default:
                                entry.getClass();
                                LifecycleObserver lifecycleObserver2 = (LifecycleObserver) entry.getKey();
                                o oVar2 = (o) entry.getValue();
                                while (true) {
                                    Lifecycle.State state7 = oVar2.a;
                                    Lifecycle.State state8 = lifecycleRegistry.i;
                                    ArrayList arrayList2 = lifecycleRegistry.h;
                                    if (state7.compareTo(state8) < 0 && !lifecycleRegistry.g) {
                                        ao aoVar5 = lifecycleRegistry.c;
                                        aoVar5.getClass();
                                        lifecycleObserver2.getClass();
                                        if (((j21) aoVar5.b).a(lifecycleObserver2)) {
                                            arrayList2.add(oVar2.a);
                                            l lVar2 = Lifecycle.Event.Companion;
                                            Lifecycle.State state9 = oVar2.a;
                                            lVar2.getClass();
                                            Lifecycle.Event eventB = l.b(state9);
                                            if (eventB == null) {
                                                oc1.a(oVar2.a, "no event up from ");
                                                return null;
                                            }
                                            oVar2.a(lifecycleOwner2, eventB);
                                            ap.D(arrayList2);
                                        }
                                    }
                                }
                                return w82.INSTANCE;
                        }
                    }
                };
                aoVar3.getClass();
                for (w80 w80Var5 = (w80) aoVar3.c; w80Var5 != null; w80Var5 = w80Var5.c) {
                    if (!w80Var5.e) {
                        function2.invoke(w80Var5);
                    }
                }
            }
        }
        this.g = false;
        this.j.setValue(getCurrentState());
    }

    @Override // androidx.lifecycle.Lifecycle
    public Lifecycle.State getCurrentState() {
        return this.i;
    }

    @Override // androidx.lifecycle.Lifecycle
    public final StateFlow getCurrentStateFlow() {
        return new cj1(this.j);
    }

    public int getObserverCount() {
        b("getObserverCount");
        return ((j21) this.c.b)._size;
    }

    public void handleLifecycleEvent(Lifecycle.Event event) {
        event.getClass();
        b("handleLifecycleEvent");
        c(event.getTargetState());
    }

    public void markState(Lifecycle.State state) {
        state.getClass();
        b("markState");
        setCurrentState(state);
    }

    @Override // androidx.lifecycle.Lifecycle
    public void removeObserver(LifecycleObserver lifecycleObserver) {
        lifecycleObserver.getClass();
        b("removeObserver");
        ao aoVar = this.c;
        aoVar.getClass();
        w80 w80Var = (w80) ((j21) aoVar.b).e(lifecycleObserver);
        if (w80Var == null) {
            return;
        }
        w80 w80Var2 = w80Var.d;
        w80 w80Var3 = w80Var.c;
        if (w80Var2 == null) {
            aoVar.c = w80Var3;
        } else {
            w80Var2.c = w80Var3;
        }
        w80 w80Var4 = w80Var.c;
        if (w80Var4 == null) {
            aoVar.d = w80Var2;
        } else {
            w80Var4.d = w80Var2;
        }
        w80Var.e = true;
    }

    public void setCurrentState(Lifecycle.State state) {
        state.getClass();
        b("setCurrentState");
        c(state);
    }

    public /* synthetic */ LifecycleRegistry(LifecycleOwner lifecycleOwner, boolean z, qw qwVar) {
        this(lifecycleOwner, z);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public LifecycleRegistry(LifecycleOwner lifecycleOwner) {
        this(lifecycleOwner, true);
        lifecycleOwner.getClass();
    }
}
