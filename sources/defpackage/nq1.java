package defpackage;

import android.os.Bundle;
import androidx.lifecycle.SavedStateHandle;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.y;
import androidx.savedstate.SavedStateRegistry;
import java.util.Arrays;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nq1 implements SavedStateRegistry.SavedStateProvider {
    public final SavedStateRegistry a;
    public boolean b;
    public Bundle c;
    public final j02 d;

    public nq1(SavedStateRegistry savedStateRegistry, ViewModelStoreOwner viewModelStoreOwner) {
        savedStateRegistry.getClass();
        this.a = savedStateRegistry;
        this.d = new j02(new ob(viewModelStoreOwner, (byte) 16));
    }

    public final void a() {
        if (this.b) {
            return;
        }
        Bundle bundleConsumeRestoredStateForKey = this.a.consumeRestoredStateForKey(y.SAVED_STATE_KEY);
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        Bundle bundle = this.c;
        if (bundle != null) {
            bundleA.putAll(bundle);
        }
        if (bundleConsumeRestoredStateForKey != null) {
            bundleA.putAll(bundleConsumeRestoredStateForKey);
        }
        this.c = bundleA;
        this.b = true;
    }

    @Override // androidx.savedstate.SavedStateRegistry.SavedStateProvider
    public final Bundle saveState() {
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        Bundle bundle = this.c;
        if (bundle != null) {
            bundleA.putAll(bundle);
        }
        for (Map.Entry entry : ((oq1) this.d.getValue()).b.entrySet()) {
            String str = (String) entry.getKey();
            Bundle bundleSaveState = ((SavedStateHandle) entry.getValue()).savedStateProvider().saveState();
            bundleSaveState.getClass();
            if (!bundleSaveState.isEmpty()) {
                str.getClass();
                bundleA.putBundle(str, bundleSaveState);
            }
        }
        this.b = false;
        return bundleA;
    }
}
