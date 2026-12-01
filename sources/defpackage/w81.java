package defpackage;

import androidx.activity.OnBackPressedDispatcher;
import androidx.core.util.Consumer;
import androidx.navigationevent.NavigationEventDispatcher;
import androidx.navigationevent.NavigationEventInput;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w81 extends NavigationEventInput {
    public final NavigationEventDispatcher d;
    public final /* synthetic */ OnBackPressedDispatcher e;

    public w81(OnBackPressedDispatcher onBackPressedDispatcher) {
        this.e = onBackPressedDispatcher;
        NavigationEventDispatcher navigationEventDispatcher = new NavigationEventDispatcher(new o2(onBackPressedDispatcher, (byte) 12));
        navigationEventDispatcher.addInput(this);
        this.d = navigationEventDispatcher;
    }

    @Override // androidx.navigationevent.NavigationEventInput
    public final void onHasEnabledHandlersChanged(boolean z) {
        OnBackPressedDispatcher onBackPressedDispatcher = this.e;
        onBackPressedDispatcher.c = z;
        Consumer consumer = onBackPressedDispatcher.b;
        if (consumer != null) {
            consumer.accept(Boolean.valueOf(z));
        }
    }
}
