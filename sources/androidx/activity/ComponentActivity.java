package androidx.activity;

import android.app.PictureInPictureUiState;
import android.content.Context;
import android.content.Intent;
import android.content.IntentSender;
import android.content.res.Configuration;
import android.os.Build;
import android.os.Bundle;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import androidx.activity.ComponentActivity;
import androidx.activity.contextaware.OnContextAvailableListener;
import androidx.activity.result.ActivityResultCallback;
import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.ActivityResultRegistry;
import androidx.activity.result.contract.ActivityResultContract;
import androidx.activity.result.contract.i;
import androidx.core.app.PictureInPictureParamsCompat;
import androidx.core.util.Consumer;
import androidx.core.view.MenuProvider;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LifecycleRegistry;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.c0;
import androidx.lifecycle.h;
import androidx.lifecycle.n;
import androidx.lifecycle.s;
import androidx.lifecycle.u;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.viewmodel.c;
import androidx.lifecycle.y;
import androidx.navigationevent.NavigationEventDispatcher;
import androidx.savedstate.SavedStateRegistry;
import androidx.tracing.Trace;
import defpackage.a91;
import defpackage.ab1;
import defpackage.ah1;
import defpackage.aq;
import defpackage.cq;
import defpackage.dq;
import defpackage.eq;
import defpackage.ez;
import defpackage.f91;
import defpackage.fq;
import defpackage.g21;
import defpackage.g91;
import defpackage.hq;
import defpackage.i91;
import defpackage.im0;
import defpackage.j02;
import defpackage.jg1;
import defpackage.kk0;
import defpackage.lg1;
import defpackage.my1;
import defpackage.ns;
import defpackage.pz0;
import defpackage.q3;
import defpackage.qq1;
import defpackage.rq1;
import defpackage.sz0;
import defpackage.tq1;
import defpackage.ua1;
import defpackage.vp;
import defpackage.vq0;
import defpackage.xg1;
import defpackage.xp;
import defpackage.yg1;
import defpackage.yp;
import defpackage.z81;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ComponentActivity extends androidx.core.app.ComponentActivity implements LifecycleOwner, ViewModelStoreOwner, h, tq1, z81, q3, a91, i91, f91, g91, pz0 {
    private static final String ACTIVITY_RESULT_TAG = "android:support:activity-result";
    private static final cq Companion = new cq();
    public static final /* synthetic */ int a = 0;
    private ViewModelStore _viewModelStore;
    private final ActivityResultRegistry activityResultRegistry;
    private int contentLayoutId;
    private final ns contextAwareHelper;
    private final vq0 defaultViewModelProviderFactory$delegate;
    private boolean dispatchingOnMultiWindowModeChanged;
    private boolean dispatchingOnPictureInPictureModeChanged;
    private final vq0 fullyDrawnReporter$delegate;
    private boolean hasPictureInPictureSystemFeature;
    private final sz0 menuHostHelper;
    private final AtomicInteger nextLocalRequestCode;
    private final vq0 onBackPressedDispatcher$delegate;
    private final vq0 onBackPressedInput$delegate;
    private final CopyOnWriteArrayList<Consumer<Configuration>> onConfigurationChangedListeners;
    private final CopyOnWriteArrayList<Consumer<g21>> onMultiWindowModeChangedListeners;
    private final CopyOnWriteArrayList<Consumer<Intent>> onNewIntentListeners;
    private final CopyOnWriteArrayList<Consumer<ua1>> onPictureInPictureModeChangedListeners;
    private final CopyOnWriteArrayList<Consumer<ab1>> onPictureInPictureUiStateChangedListeners;
    private final CopyOnWriteArrayList<Consumer<Integer>> onTrimMemoryListeners;
    private final CopyOnWriteArrayList<Runnable> onUserLeaveHintListeners;
    private final eq reportFullyDrawnExecutor;
    private final rq1 savedStateRegistryController;

    public ComponentActivity() {
        this.contextAwareHelper = new ns();
        final byte b = 1;
        this.menuHostHelper = new sz0(new yp(this, (byte) 1));
        rq1.Companion.getClass();
        rq1 rq1VarA = qq1.a(this);
        this.savedStateRegistryController = rq1VarA;
        this.reportFullyDrawnExecutor = new fq(this);
        this.fullyDrawnReporter$delegate = new j02(new xp(this, (byte) 3));
        this.nextLocalRequestCode = new AtomicInteger();
        this.activityResultRegistry = new hq(this);
        this.onConfigurationChangedListeners = new CopyOnWriteArrayList<>();
        this.onTrimMemoryListeners = new CopyOnWriteArrayList<>();
        this.onNewIntentListeners = new CopyOnWriteArrayList<>();
        this.onMultiWindowModeChangedListeners = new CopyOnWriteArrayList<>();
        this.onPictureInPictureModeChangedListeners = new CopyOnWriteArrayList<>();
        this.onPictureInPictureUiStateChangedListeners = new CopyOnWriteArrayList<>();
        this.onUserLeaveHintListeners = new CopyOnWriteArrayList<>();
        this.onBackPressedInput$delegate = new j02(new xp(this, (byte) 4));
        if (getLifecycle() == null) {
            my1.k("getLifecycle() returned null in ComponentActivity's constructor. Please make sure you are lazily constructing your Lifecycle in the first call to getLifecycle() rather than relying on field initialization.");
            throw null;
        }
        final byte b2 = 0;
        getLifecycle().addObserver(new n(this) { // from class: bq
            public final /* synthetic */ ComponentActivity b;

            {
                this.b = this;
            }

            @Override // androidx.lifecycle.n
            public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
                Window window;
                View viewPeekDecorView;
                byte b3 = b2;
                ComponentActivity componentActivity = this.b;
                switch (b3) {
                    case 0:
                        int i = ComponentActivity.a;
                        if (event == Lifecycle.Event.ON_STOP && (window = componentActivity.getWindow()) != null && (viewPeekDecorView = window.peekDecorView()) != null) {
                            viewPeekDecorView.cancelPendingInputEvents();
                            break;
                        }
                        break;
                    default:
                        ComponentActivity.a(componentActivity, lifecycleOwner, event);
                        break;
                }
            }
        });
        getLifecycle().addObserver(new n(this) { // from class: bq
            public final /* synthetic */ ComponentActivity b;

            {
                this.b = this;
            }

            @Override // androidx.lifecycle.n
            public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
                Window window;
                View viewPeekDecorView;
                byte b3 = b;
                ComponentActivity componentActivity = this.b;
                switch (b3) {
                    case 0:
                        int i = ComponentActivity.a;
                        if (event == Lifecycle.Event.ON_STOP && (window = componentActivity.getWindow()) != null && (viewPeekDecorView = window.peekDecorView()) != null) {
                            viewPeekDecorView.cancelPendingInputEvents();
                            break;
                        }
                        break;
                    default:
                        ComponentActivity.a(componentActivity, lifecycleOwner, event);
                        break;
                }
            }
        });
        getLifecycle().addObserver(new aq(this));
        rq1VarA.a.a();
        y.b(this);
        if (Build.VERSION.SDK_INT == 23) {
            getLifecycle().addObserver(new kk0(this));
        }
        getSavedStateRegistry().registerSavedStateProvider(ACTIVITY_RESULT_TAG, new vp(this, b2));
        addOnContextAvailableListener(new OnContextAvailableListener() { // from class: wp
            @Override // androidx.activity.contextaware.OnContextAvailableListener
            public final void onContextAvailable(Context context) {
                ComponentActivity.c(this.a, context);
            }
        });
        this.defaultViewModelProviderFactory$delegate = new j02(new xp(this, b2));
        this.onBackPressedDispatcher$delegate = new j02(new xp(this, b));
    }

    public static final void a(ComponentActivity componentActivity, LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        if (event == Lifecycle.Event.ON_DESTROY) {
            componentActivity.contextAwareHelper.b = null;
            if (!componentActivity.isChangingConfigurations()) {
                componentActivity.getViewModelStore().clear();
            }
            fq fqVar = (fq) componentActivity.reportFullyDrawnExecutor;
            ComponentActivity componentActivity2 = fqVar.d;
            componentActivity2.getWindow().getDecorView().removeCallbacks(fqVar);
            componentActivity2.getWindow().getDecorView().getViewTreeObserver().removeOnDrawListener(fqVar);
        }
    }

    public static final void access$ensureViewModelStore(ComponentActivity componentActivity) {
        if (componentActivity._viewModelStore == null) {
            dq dqVar = (dq) componentActivity.getLastNonConfigurationInstance();
            if (dqVar != null) {
                componentActivity._viewModelStore = dqVar.b;
            }
            if (componentActivity._viewModelStore == null) {
                componentActivity._viewModelStore = new ViewModelStore();
            }
        }
    }

    public static final Bundle b(ComponentActivity componentActivity) {
        Bundle bundle = new Bundle();
        componentActivity.activityResultRegistry.onSaveInstanceState(bundle);
        return bundle;
    }

    public static final void c(ComponentActivity componentActivity, Context context) {
        context.getClass();
        Bundle bundleConsumeRestoredStateForKey = componentActivity.getSavedStateRegistry().consumeRestoredStateForKey(ACTIVITY_RESULT_TAG);
        if (bundleConsumeRestoredStateForKey != null) {
            componentActivity.activityResultRegistry.onRestoreInstanceState(bundleConsumeRestoredStateForKey);
        }
    }

    public static final FullyDrawnReporter d(ComponentActivity componentActivity) {
        return new FullyDrawnReporter(componentActivity.reportFullyDrawnExecutor, new xp(componentActivity, (byte) 2));
    }

    public static final void e(ComponentActivity componentActivity) {
        try {
            super.onBackPressed();
        } catch (IllegalStateException e) {
            if (!im0.c(e.getMessage(), "Can not perform this action after onSaveInstanceState")) {
                throw e;
            }
        } catch (NullPointerException e2) {
            if (!im0.c(e2.getMessage(), "Attempt to invoke virtual method 'android.os.Handler android.app.FragmentHostCallback.getHandler()' on a null object reference")) {
                throw e2;
            }
        }
    }

    @Override // android.app.Activity
    public void addContentView(View view, ViewGroup.LayoutParams layoutParams) {
        initializeViewTreeOwners();
        eq eqVar = this.reportFullyDrawnExecutor;
        View decorView = getWindow().getDecorView();
        decorView.getClass();
        ((fq) eqVar).a(decorView);
        super.addContentView(view, layoutParams);
    }

    @Override // defpackage.pz0
    public void addMenuProvider(MenuProvider menuProvider) {
        menuProvider.getClass();
        sz0 sz0Var = this.menuHostHelper;
        sz0Var.b.add(menuProvider);
        sz0Var.a.run();
    }

    @Override // defpackage.a91
    public final void addOnConfigurationChangedListener(Consumer<Configuration> consumer) {
        consumer.getClass();
        this.onConfigurationChangedListeners.add(consumer);
    }

    public final void addOnContextAvailableListener(OnContextAvailableListener onContextAvailableListener) {
        onContextAvailableListener.getClass();
        ns nsVar = this.contextAwareHelper;
        nsVar.getClass();
        ComponentActivity componentActivity = nsVar.b;
        if (componentActivity != null) {
            onContextAvailableListener.onContextAvailable(componentActivity);
        }
        nsVar.a.add(onContextAvailableListener);
    }

    @Override // defpackage.f91
    public final void addOnMultiWindowModeChangedListener(Consumer<g21> consumer) {
        consumer.getClass();
        this.onMultiWindowModeChangedListeners.add(consumer);
    }

    public final void addOnNewIntentListener(Consumer<Intent> consumer) {
        consumer.getClass();
        this.onNewIntentListeners.add(consumer);
    }

    @Override // defpackage.g91
    public final void addOnPictureInPictureModeChangedListener(Consumer<ua1> consumer) {
        consumer.getClass();
        this.onPictureInPictureModeChangedListeners.add(consumer);
    }

    public final void addOnPictureInPictureUiStateChangedListener(Consumer<ab1> consumer) {
        consumer.getClass();
        this.onPictureInPictureUiStateChangedListeners.add(consumer);
    }

    @Override // defpackage.i91
    public final void addOnTrimMemoryListener(Consumer<Integer> consumer) {
        consumer.getClass();
        this.onTrimMemoryListeners.add(consumer);
    }

    public final void addOnUserLeaveHintListener(Runnable runnable) {
        runnable.getClass();
        this.onUserLeaveHintListeners.add(runnable);
    }

    public final void enterPictureInPictureMode(PictureInPictureParamsCompat pictureInPictureParamsCompat) {
        pictureInPictureParamsCompat.getClass();
        if (this.hasPictureInPictureSystemFeature && pictureInPictureParamsCompat.isEnabled()) {
            int i = Build.VERSION.SDK_INT;
            if (i >= 26) {
                enterPictureInPictureMode(pictureInPictureParamsCompat.toPictureInPictureParams());
            } else if (i >= 24) {
                enterPictureInPictureMode();
            }
        }
    }

    @Override // defpackage.q3
    public final ActivityResultRegistry getActivityResultRegistry() {
        return this.activityResultRegistry;
    }

    @Override // androidx.lifecycle.h
    public CreationExtras getDefaultViewModelCreationExtras() {
        c cVar = new c(0);
        if (getApplication() != null) {
            cVar.a(c0.APPLICATION_KEY, getApplication());
        }
        cVar.a(y.SAVED_STATE_REGISTRY_OWNER_KEY, this);
        cVar.a(y.VIEW_MODEL_STORE_OWNER_KEY, this);
        Intent intent = getIntent();
        Bundle extras = intent != null ? intent.getExtras() : null;
        if (extras != null) {
            cVar.a(y.DEFAULT_ARGS_KEY, extras);
        }
        return cVar;
    }

    @Override // androidx.lifecycle.h
    public ViewModelProvider.Factory getDefaultViewModelProviderFactory() {
        return (ViewModelProvider.Factory) this.defaultViewModelProviderFactory$delegate.getValue();
    }

    public FullyDrawnReporter getFullyDrawnReporter() {
        return (FullyDrawnReporter) this.fullyDrawnReporter$delegate.getValue();
    }

    public Object getLastCustomNonConfigurationInstance() {
        dq dqVar = (dq) getLastNonConfigurationInstance();
        if (dqVar != null) {
            return dqVar.a;
        }
        return null;
    }

    @Override // androidx.core.app.ComponentActivity, androidx.lifecycle.LifecycleOwner
    public Lifecycle getLifecycle() {
        return super.getLifecycle();
    }

    public NavigationEventDispatcher getNavigationEventDispatcher() {
        return getOnBackPressedDispatcher().a().d;
    }

    @Override // defpackage.z81
    public final OnBackPressedDispatcher getOnBackPressedDispatcher() {
        return (OnBackPressedDispatcher) this.onBackPressedDispatcher$delegate.getValue();
    }

    @Override // defpackage.tq1
    public final SavedStateRegistry getSavedStateRegistry() {
        return this.savedStateRegistryController.b;
    }

    @Override // androidx.lifecycle.ViewModelStoreOwner
    public ViewModelStore getViewModelStore() {
        if (getApplication() == null) {
            my1.k("Your activity is not yet attached to the Application instance. You can't request ViewModel before onCreate call.");
            return null;
        }
        ViewModelStore viewModelStore = this._viewModelStore;
        if (viewModelStore == null) {
            dq dqVar = (dq) getLastNonConfigurationInstance();
            if (dqVar != null) {
                this._viewModelStore = dqVar.b;
            }
            viewModelStore = this._viewModelStore;
            if (viewModelStore == null) {
                viewModelStore = new ViewModelStore();
                this._viewModelStore = viewModelStore;
            }
        }
        viewModelStore.getClass();
        return viewModelStore;
    }

    public void initializeViewTreeOwners() {
        View decorView = getWindow().getDecorView();
        decorView.getClass();
        decorView.setTag(xg1.view_tree_lifecycle_owner, this);
        View decorView2 = getWindow().getDecorView();
        decorView2.getClass();
        decorView2.setTag(yg1.view_tree_view_model_store_owner, this);
        View decorView3 = getWindow().getDecorView();
        decorView3.getClass();
        decorView3.setTag(lg1.view_tree_saved_state_registry_owner, this);
        View decorView4 = getWindow().getDecorView();
        decorView4.getClass();
        decorView4.setTag(ah1.view_tree_on_back_pressed_dispatcher_owner, this);
        View decorView5 = getWindow().getDecorView();
        decorView5.getClass();
        decorView5.setTag(ah1.report_drawn, this);
        View decorView6 = getWindow().getDecorView();
        decorView6.getClass();
        decorView6.setTag(jg1.view_tree_navigation_event_dispatcher_owner, this);
    }

    public void invalidateMenu() {
        invalidateOptionsMenu();
    }

    @Override // android.app.Activity
    public void onActivityResult(int i, int i2, Intent intent) {
        if (this.activityResultRegistry.dispatchResult(i, i2, intent)) {
            return;
        }
        super.onActivityResult(i, i2, intent);
    }

    @Override // android.app.Activity
    public void onBackPressed() {
        ((ez) this.onBackPressedInput$delegate.getValue()).dispatchOnBackCompleted();
    }

    @Override // android.app.Activity, android.content.ComponentCallbacks
    public void onConfigurationChanged(Configuration configuration) {
        configuration.getClass();
        super.onConfigurationChanged(configuration);
        Iterator<Consumer<Configuration>> it = this.onConfigurationChangedListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(configuration);
        }
    }

    @Override // androidx.core.app.ComponentActivity, android.app.Activity
    public void onCreate(Bundle bundle) {
        this.savedStateRegistryController.a(bundle);
        ns nsVar = this.contextAwareHelper;
        nsVar.getClass();
        nsVar.b = this;
        Iterator it = nsVar.a.iterator();
        while (it.hasNext()) {
            ((OnContextAvailableListener) it.next()).onContextAvailable(this);
        }
        super.onCreate(bundle);
        u.Companion.getClass();
        s.b(this);
        int i = this.contentLayoutId;
        if (i != 0) {
            setContentView(i);
        }
        this.hasPictureInPictureSystemFeature = getPackageManager().hasSystemFeature("android.software.picture_in_picture");
    }

    @Override // android.app.Activity, android.view.Window.Callback
    public boolean onCreatePanelMenu(int i, Menu menu) {
        menu.getClass();
        if (i != 0) {
            return true;
        }
        super.onCreatePanelMenu(i, menu);
        sz0 sz0Var = this.menuHostHelper;
        MenuInflater menuInflater = getMenuInflater();
        Iterator it = sz0Var.b.iterator();
        while (it.hasNext()) {
            ((MenuProvider) it.next()).onCreateMenu(menu, menuInflater);
        }
        return true;
    }

    @Override // android.app.Activity, android.view.Window.Callback
    public boolean onMenuItemSelected(int i, MenuItem menuItem) {
        menuItem.getClass();
        if (super.onMenuItemSelected(i, menuItem)) {
            return true;
        }
        if (i == 0) {
            Iterator it = this.menuHostHelper.b.iterator();
            while (it.hasNext()) {
                if (((MenuProvider) it.next()).onMenuItemSelected(menuItem)) {
                    return true;
                }
            }
        }
        return false;
    }

    @Override // android.app.Activity
    public void onMultiWindowModeChanged(boolean z, Configuration configuration) {
        configuration.getClass();
        this.dispatchingOnMultiWindowModeChanged = true;
        try {
            super.onMultiWindowModeChanged(z, configuration);
            this.dispatchingOnMultiWindowModeChanged = false;
            Iterator<Consumer<g21>> it = this.onMultiWindowModeChangedListeners.iterator();
            it.getClass();
            while (it.hasNext()) {
                it.next().accept(new g21(z));
            }
        } catch (Throwable th) {
            this.dispatchingOnMultiWindowModeChanged = false;
            throw th;
        }
    }

    @Override // android.app.Activity
    public void onNewIntent(Intent intent) {
        intent.getClass();
        super.onNewIntent(intent);
        Iterator<Consumer<Intent>> it = this.onNewIntentListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(intent);
        }
    }

    @Override // android.app.Activity, android.view.Window.Callback
    public void onPanelClosed(int i, Menu menu) {
        menu.getClass();
        Iterator it = this.menuHostHelper.b.iterator();
        while (it.hasNext()) {
            ((MenuProvider) it.next()).onMenuClosed(menu);
        }
        super.onPanelClosed(i, menu);
    }

    @Override // android.app.Activity
    public void onPictureInPictureModeChanged(boolean z, Configuration configuration) {
        configuration.getClass();
        this.dispatchingOnPictureInPictureModeChanged = true;
        try {
            super.onPictureInPictureModeChanged(z, configuration);
            this.dispatchingOnPictureInPictureModeChanged = false;
            Iterator<Consumer<ua1>> it = this.onPictureInPictureModeChangedListeners.iterator();
            it.getClass();
            while (it.hasNext()) {
                it.next().accept(new ua1(z));
            }
        } catch (Throwable th) {
            this.dispatchingOnPictureInPictureModeChanged = false;
            throw th;
        }
    }

    @Override // android.app.Activity
    public void onPictureInPictureUiStateChanged(PictureInPictureUiState pictureInPictureUiState) {
        ab1 ab1Var;
        pictureInPictureUiState.getClass();
        super.onPictureInPictureUiStateChanged(pictureInPictureUiState);
        ab1.Companion.getClass();
        int i = Build.VERSION.SDK_INT;
        if (i >= 35) {
            pictureInPictureUiState.isStashed();
            pictureInPictureUiState.isTransitioningToPip();
            ab1Var = new ab1();
        } else if (i >= 31) {
            pictureInPictureUiState.isStashed();
            ab1Var = new ab1();
        } else {
            ab1Var = new ab1();
        }
        Iterator<Consumer<ab1>> it = this.onPictureInPictureUiStateChangedListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(ab1Var);
        }
    }

    @Override // android.app.Activity, android.view.Window.Callback
    public boolean onPreparePanel(int i, View view, Menu menu) {
        menu.getClass();
        if (i != 0) {
            return true;
        }
        super.onPreparePanel(i, view, menu);
        Iterator it = this.menuHostHelper.b.iterator();
        while (it.hasNext()) {
            ((MenuProvider) it.next()).onPrepareMenu(menu);
        }
        return true;
    }

    @Override // android.app.Activity
    public void onRequestPermissionsResult(int i, String[] strArr, int[] iArr) {
        strArr.getClass();
        iArr.getClass();
        if (this.activityResultRegistry.dispatchResult(i, -1, new Intent().putExtra(i.EXTRA_PERMISSIONS, strArr).putExtra(i.EXTRA_PERMISSION_GRANT_RESULTS, iArr))) {
            return;
        }
        super.onRequestPermissionsResult(i, strArr, iArr);
    }

    public Object onRetainCustomNonConfigurationInstance() {
        return null;
    }

    @Override // android.app.Activity
    public final Object onRetainNonConfigurationInstance() {
        dq dqVar;
        Object objOnRetainCustomNonConfigurationInstance = onRetainCustomNonConfigurationInstance();
        ViewModelStore viewModelStore = this._viewModelStore;
        if (viewModelStore == null && (dqVar = (dq) getLastNonConfigurationInstance()) != null) {
            viewModelStore = dqVar.b;
        }
        if (viewModelStore == null && objOnRetainCustomNonConfigurationInstance == null) {
            return null;
        }
        dq dqVar2 = new dq();
        dqVar2.a = objOnRetainCustomNonConfigurationInstance;
        dqVar2.b = viewModelStore;
        return dqVar2;
    }

    @Override // androidx.core.app.ComponentActivity, android.app.Activity
    public void onSaveInstanceState(Bundle bundle) {
        bundle.getClass();
        if (getLifecycle() instanceof LifecycleRegistry) {
            Lifecycle lifecycle = getLifecycle();
            lifecycle.getClass();
            ((LifecycleRegistry) lifecycle).setCurrentState(Lifecycle.State.CREATED);
        }
        super.onSaveInstanceState(bundle);
        this.savedStateRegistryController.b(bundle);
    }

    @Override // android.app.Activity, android.content.ComponentCallbacks2
    public void onTrimMemory(int i) {
        super.onTrimMemory(i);
        Iterator<Consumer<Integer>> it = this.onTrimMemoryListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(Integer.valueOf(i));
        }
    }

    @Override // android.app.Activity
    public void onUserLeaveHint() {
        super.onUserLeaveHint();
        Iterator<Runnable> it = this.onUserLeaveHintListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().run();
        }
    }

    public Context peekAvailableContext() {
        return this.contextAwareHelper.b;
    }

    public final <I, O> ActivityResultLauncher<I> registerForActivityResult(ActivityResultContract<I, O> activityResultContract, ActivityResultRegistry activityResultRegistry, ActivityResultCallback<O> activityResultCallback) {
        activityResultContract.getClass();
        activityResultRegistry.getClass();
        activityResultCallback.getClass();
        return activityResultRegistry.register("activity_rq#" + this.nextLocalRequestCode.getAndIncrement(), this, activityResultContract, activityResultCallback);
    }

    @Override // defpackage.pz0
    public void removeMenuProvider(MenuProvider menuProvider) {
        menuProvider.getClass();
        this.menuHostHelper.c(menuProvider);
    }

    @Override // defpackage.a91
    public final void removeOnConfigurationChangedListener(Consumer<Configuration> consumer) {
        consumer.getClass();
        this.onConfigurationChangedListeners.remove(consumer);
    }

    public final void removeOnContextAvailableListener(OnContextAvailableListener onContextAvailableListener) {
        onContextAvailableListener.getClass();
        ns nsVar = this.contextAwareHelper;
        nsVar.getClass();
        nsVar.a.remove(onContextAvailableListener);
    }

    @Override // defpackage.f91
    public final void removeOnMultiWindowModeChangedListener(Consumer<g21> consumer) {
        consumer.getClass();
        this.onMultiWindowModeChangedListeners.remove(consumer);
    }

    public final void removeOnNewIntentListener(Consumer<Intent> consumer) {
        consumer.getClass();
        this.onNewIntentListeners.remove(consumer);
    }

    @Override // defpackage.g91
    public final void removeOnPictureInPictureModeChangedListener(Consumer<ua1> consumer) {
        consumer.getClass();
        this.onPictureInPictureModeChangedListeners.remove(consumer);
    }

    public final void removeOnPictureInPictureUiStateChangedListener(Consumer<ab1> consumer) {
        consumer.getClass();
        this.onPictureInPictureUiStateChangedListeners.remove(consumer);
    }

    @Override // defpackage.i91
    public final void removeOnTrimMemoryListener(Consumer<Integer> consumer) {
        consumer.getClass();
        this.onTrimMemoryListeners.remove(consumer);
    }

    public final void removeOnUserLeaveHintListener(Runnable runnable) {
        runnable.getClass();
        this.onUserLeaveHintListeners.remove(runnable);
    }

    @Override // android.app.Activity
    public void reportFullyDrawn() {
        try {
            if (Trace.isEnabled()) {
                Trace.beginSection("reportFullyDrawn() for ComponentActivity");
            }
            super.reportFullyDrawn();
            getFullyDrawnReporter().fullyDrawnReported();
        } finally {
            Trace.endSection();
        }
    }

    @Override // android.app.Activity
    public void setContentView(int i) {
        initializeViewTreeOwners();
        eq eqVar = this.reportFullyDrawnExecutor;
        View decorView = getWindow().getDecorView();
        decorView.getClass();
        ((fq) eqVar).a(decorView);
        super.setContentView(i);
    }

    public final void setPictureInPictureParams(PictureInPictureParamsCompat pictureInPictureParamsCompat) {
        pictureInPictureParamsCompat.getClass();
        if (!this.hasPictureInPictureSystemFeature || Build.VERSION.SDK_INT < 26) {
            return;
        }
        setPictureInPictureParams(pictureInPictureParamsCompat.toPictureInPictureParams());
    }

    @Override // android.app.Activity
    public void startActivityForResult(Intent intent, int i) {
        intent.getClass();
        super.startActivityForResult(intent, i);
    }

    @Override // android.app.Activity
    public void startIntentSenderForResult(IntentSender intentSender, int i, Intent intent, int i2, int i3, int i4) throws IntentSender.SendIntentException {
        intentSender.getClass();
        super.startIntentSenderForResult(intentSender, i, intent, i2, i3, i4);
    }

    @Override // android.app.Activity
    public void startActivityForResult(Intent intent, int i, Bundle bundle) {
        intent.getClass();
        super.startActivityForResult(intent, i, bundle);
    }

    @Override // android.app.Activity
    public void startIntentSenderForResult(IntentSender intentSender, int i, Intent intent, int i2, int i3, int i4, Bundle bundle) throws IntentSender.SendIntentException {
        intentSender.getClass();
        super.startIntentSenderForResult(intentSender, i, intent, i2, i3, i4, bundle);
    }

    public void addMenuProvider(MenuProvider menuProvider, LifecycleOwner lifecycleOwner) {
        menuProvider.getClass();
        lifecycleOwner.getClass();
        this.menuHostHelper.a(menuProvider, lifecycleOwner);
    }

    public void addMenuProvider(MenuProvider menuProvider, LifecycleOwner lifecycleOwner, Lifecycle.State state) {
        menuProvider.getClass();
        lifecycleOwner.getClass();
        state.getClass();
        this.menuHostHelper.b(menuProvider, lifecycleOwner, state);
    }

    @Override // android.app.Activity
    public void setContentView(View view) {
        initializeViewTreeOwners();
        eq eqVar = this.reportFullyDrawnExecutor;
        View decorView = getWindow().getDecorView();
        decorView.getClass();
        ((fq) eqVar).a(decorView);
        super.setContentView(view);
    }

    @Override // android.app.Activity
    public void setContentView(View view, ViewGroup.LayoutParams layoutParams) {
        initializeViewTreeOwners();
        eq eqVar = this.reportFullyDrawnExecutor;
        View decorView = getWindow().getDecorView();
        decorView.getClass();
        ((fq) eqVar).a(decorView);
        super.setContentView(view, layoutParams);
    }

    public final <I, O> ActivityResultLauncher<I> registerForActivityResult(ActivityResultContract<I, O> activityResultContract, ActivityResultCallback<O> activityResultCallback) {
        activityResultContract.getClass();
        activityResultCallback.getClass();
        return registerForActivityResult(activityResultContract, this.activityResultRegistry, activityResultCallback);
    }

    @Override // android.app.Activity
    public void onMultiWindowModeChanged(boolean z) {
        if (this.dispatchingOnMultiWindowModeChanged) {
            return;
        }
        Iterator<Consumer<g21>> it = this.onMultiWindowModeChangedListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(new g21(z));
        }
    }

    @Override // android.app.Activity
    public void onPictureInPictureModeChanged(boolean z) {
        if (this.dispatchingOnPictureInPictureModeChanged) {
            return;
        }
        Iterator<Consumer<ua1>> it = this.onPictureInPictureModeChangedListeners.iterator();
        it.getClass();
        while (it.hasNext()) {
            it.next().accept(new ua1(z));
        }
    }

    public ComponentActivity(int i) {
        this();
        this.contentLayoutId = i;
    }
}
