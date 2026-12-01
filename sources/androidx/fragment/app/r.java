package androidx.fragment.app;

import android.view.LayoutInflater;
import android.view.View;
import android.view.Window;
import androidx.activity.OnBackPressedDispatcher;
import androidx.activity.result.ActivityResultRegistry;
import androidx.core.app.ActivityCompat;
import androidx.core.util.Consumer;
import androidx.core.view.MenuProvider;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.savedstate.SavedStateRegistry;
import defpackage.a91;
import defpackage.f91;
import defpackage.g91;
import defpackage.i91;
import defpackage.pz0;
import defpackage.q3;
import defpackage.tq1;
import defpackage.z81;
import java.io.FileDescriptor;
import java.io.PrintWriter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r extends FragmentHostCallback implements a91, i91, f91, g91, ViewModelStoreOwner, z81, q3, tq1, FragmentOnAttachListener, pz0 {
    public final /* synthetic */ FragmentActivity f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public r(FragmentActivity fragmentActivity) {
        super(fragmentActivity);
        this.f = fragmentActivity;
    }

    @Override // defpackage.pz0
    public final void addMenuProvider(MenuProvider menuProvider) {
        this.f.addMenuProvider(menuProvider);
    }

    @Override // defpackage.a91
    public final void addOnConfigurationChangedListener(Consumer consumer) {
        this.f.addOnConfigurationChangedListener(consumer);
    }

    @Override // defpackage.f91
    public final void addOnMultiWindowModeChangedListener(Consumer consumer) {
        this.f.addOnMultiWindowModeChangedListener(consumer);
    }

    @Override // defpackage.g91
    public final void addOnPictureInPictureModeChangedListener(Consumer consumer) {
        this.f.addOnPictureInPictureModeChangedListener(consumer);
    }

    @Override // defpackage.i91
    public final void addOnTrimMemoryListener(Consumer consumer) {
        this.f.addOnTrimMemoryListener(consumer);
    }

    @Override // defpackage.q3
    public final ActivityResultRegistry getActivityResultRegistry() {
        return this.f.getActivityResultRegistry();
    }

    @Override // androidx.lifecycle.LifecycleOwner
    public final Lifecycle getLifecycle() {
        return this.f.mFragmentLifecycleRegistry;
    }

    @Override // defpackage.z81
    public final OnBackPressedDispatcher getOnBackPressedDispatcher() {
        return this.f.getOnBackPressedDispatcher();
    }

    @Override // defpackage.tq1
    public final SavedStateRegistry getSavedStateRegistry() {
        return this.f.getSavedStateRegistry();
    }

    @Override // androidx.lifecycle.ViewModelStoreOwner
    public final ViewModelStore getViewModelStore() {
        return this.f.getViewModelStore();
    }

    @Override // androidx.fragment.app.FragmentOnAttachListener
    public final void onAttachFragment(FragmentManager fragmentManager, Fragment fragment) {
        this.f.onAttachFragment(fragment);
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final void onDump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        this.f.dump(str, fileDescriptor, printWriter, strArr);
    }

    @Override // androidx.fragment.app.FragmentHostCallback, androidx.fragment.app.FragmentContainer
    public final View onFindViewById(int i) {
        return this.f.findViewById(i);
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final Object onGetHost() {
        return this.f;
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final LayoutInflater onGetLayoutInflater() {
        FragmentActivity fragmentActivity = this.f;
        return fragmentActivity.getLayoutInflater().cloneInContext(fragmentActivity);
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final int onGetWindowAnimations() {
        Window window = this.f.getWindow();
        if (window == null) {
            return 0;
        }
        return window.getAttributes().windowAnimations;
    }

    @Override // androidx.fragment.app.FragmentHostCallback, androidx.fragment.app.FragmentContainer
    public final boolean onHasView() {
        Window window = this.f.getWindow();
        return (window == null || window.peekDecorView() == null) ? false : true;
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final boolean onHasWindowAnimations() {
        return this.f.getWindow() != null;
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final boolean onShouldSaveFragmentState(Fragment fragment) {
        return !this.f.isFinishing();
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final boolean onShouldShowRequestPermissionRationale(String str) {
        return ActivityCompat.shouldShowRequestPermissionRationale(this.f, str);
    }

    @Override // androidx.fragment.app.FragmentHostCallback
    public final void onSupportInvalidateOptionsMenu() {
        this.f.invalidateMenu();
    }

    @Override // defpackage.pz0
    public final void removeMenuProvider(MenuProvider menuProvider) {
        this.f.removeMenuProvider(menuProvider);
    }

    @Override // defpackage.a91
    public final void removeOnConfigurationChangedListener(Consumer consumer) {
        this.f.removeOnConfigurationChangedListener(consumer);
    }

    @Override // defpackage.f91
    public final void removeOnMultiWindowModeChangedListener(Consumer consumer) {
        this.f.removeOnMultiWindowModeChangedListener(consumer);
    }

    @Override // defpackage.g91
    public final void removeOnPictureInPictureModeChangedListener(Consumer consumer) {
        this.f.removeOnPictureInPictureModeChangedListener(consumer);
    }

    @Override // defpackage.i91
    public final void removeOnTrimMemoryListener(Consumer consumer) {
        this.f.removeOnTrimMemoryListener(consumer);
    }
}
