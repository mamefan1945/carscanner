package androidx.lifecycle;

import android.os.Bundle;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.savedstate.SavedStateRegistry;
import defpackage.ah2;
import defpackage.gq1;
import defpackage.jj1;
import defpackage.kq1;
import defpackage.lq1;
import defpackage.mq1;
import defpackage.my1;
import defpackage.nq1;
import defpackage.oq1;
import defpackage.pj1;
import defpackage.tq1;
import defpackage.z40;
import defpackage.z91;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class y {
    public static final String SAVED_STATE_KEY = "androidx.lifecycle.internal.SavedStateHandlesProvider";
    public static final String VIEWMODEL_KEY = "androidx.lifecycle.internal.SavedStateHandlesVM";
    public static final CreationExtras.Key<tq1> SAVED_STATE_REGISTRY_OWNER_KEY = new kq1();
    public static final CreationExtras.Key<ViewModelStoreOwner> VIEW_MODEL_STORE_OWNER_KEY = new lq1();
    public static final CreationExtras.Key<Bundle> DEFAULT_ARGS_KEY = new mq1();

    public static final SavedStateHandle a(CreationExtras creationExtras) {
        tq1 tq1Var = (tq1) creationExtras.get(SAVED_STATE_REGISTRY_OWNER_KEY);
        Bundle bundle = null;
        if (tq1Var == null) {
            jj1.h("CreationExtras must have a value by `SAVED_STATE_REGISTRY_OWNER_KEY`");
            return null;
        }
        ViewModelStoreOwner viewModelStoreOwner = (ViewModelStoreOwner) creationExtras.get(VIEW_MODEL_STORE_OWNER_KEY);
        if (viewModelStoreOwner == null) {
            jj1.h("CreationExtras must have a value by `VIEW_MODEL_STORE_OWNER_KEY`");
            return null;
        }
        Bundle bundle2 = (Bundle) creationExtras.get(DEFAULT_ARGS_KEY);
        String str = (String) creationExtras.get(ViewModelProvider.VIEW_MODEL_KEY);
        if (str == null) {
            jj1.h("CreationExtras must have a value by `VIEW_MODEL_KEY`");
            return null;
        }
        SavedStateRegistry.SavedStateProvider savedStateProvider = tq1Var.getSavedStateRegistry().getSavedStateProvider(SAVED_STATE_KEY);
        nq1 nq1Var = savedStateProvider instanceof nq1 ? (nq1) savedStateProvider : null;
        if (nq1Var == null) {
            my1.k("enableSavedStateHandles() wasn't called prior to createSavedStateHandle() call");
            return null;
        }
        oq1 oq1VarC = c(viewModelStoreOwner);
        SavedStateHandle savedStateHandle = (SavedStateHandle) oq1VarC.b.get(str);
        if (savedStateHandle != null) {
            return savedStateHandle;
        }
        gq1 gq1Var = SavedStateHandle.Companion;
        nq1Var.a();
        Bundle bundle3 = nq1Var.c;
        if (bundle3 != null && bundle3.containsKey(str)) {
            Bundle bundle4 = bundle3.getBundle(str);
            if (bundle4 == null) {
                z40.INSTANCE.getClass();
                bundle4 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            bundle3.remove(str);
            if (bundle3.isEmpty()) {
                nq1Var.c = null;
            }
            bundle = bundle4;
        }
        gq1Var.getClass();
        SavedStateHandle savedStateHandleA = gq1.a(bundle, bundle2);
        oq1VarC.b.put(str, savedStateHandleA);
        return savedStateHandleA;
    }

    public static final void b(tq1 tq1Var) {
        Lifecycle.State currentState = tq1Var.getLifecycle().getCurrentState();
        if (currentState != Lifecycle.State.INITIALIZED && currentState != Lifecycle.State.CREATED) {
            jj1.j("Failed to enable `SavedStateHandle` for `", tq1Var, "`. The `Lifecycle.State` must be `INITIALIZED` or `CREATED`, but was `", currentState, "`. You must call `enableSavedStateHandles()` before the `Lifecycle.State` moves to `STARTED`.");
        } else if (tq1Var.getSavedStateRegistry().getSavedStateProvider(SAVED_STATE_KEY) == null) {
            nq1 nq1Var = new nq1(tq1Var.getSavedStateRegistry(), (ViewModelStoreOwner) tq1Var);
            tq1Var.getSavedStateRegistry().registerSavedStateProvider(SAVED_STATE_KEY, nq1Var);
            tq1Var.getLifecycle().addObserver(new v(nq1Var));
        }
    }

    public static final oq1 c(ViewModelStoreOwner viewModelStoreOwner) {
        d0 d0Var = ViewModelProvider.Companion;
        x xVar = new x();
        CreationExtras defaultViewModelCreationExtras = viewModelStoreOwner instanceof h ? ((h) viewModelStoreOwner).getDefaultViewModelCreationExtras() : androidx.lifecycle.viewmodel.b.INSTANCE;
        d0Var.getClass();
        defaultViewModelCreationExtras.getClass();
        return (oq1) new ViewModelProvider(viewModelStoreOwner.getViewModelStore(), xVar, defaultViewModelCreationExtras).get(VIEWMODEL_KEY, pj1.a(oq1.class));
    }
}
