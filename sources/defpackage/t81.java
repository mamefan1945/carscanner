package defpackage;

import androidx.activity.BackEventCompat;
import androidx.activity.OnBackPressedCallback;
import androidx.navigationevent.NavigationEvent;
import androidx.navigationevent.NavigationEventHandler;
import androidx.navigationevent.NavigationEventInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t81 extends NavigationEventHandler {
    public final OnBackPressedCallback h;
    public boolean i;

    public t81(OnBackPressedCallback onBackPressedCallback, NavigationEventInfo navigationEventInfo) {
        super(navigationEventInfo, onBackPressedCallback.isEnabled());
        this.h = onBackPressedCallback;
        this.i = true;
    }

    public final void b(boolean z) {
        this.i = z;
        setBackEnabled(z && this.h.isEnabled());
    }

    @Override // androidx.navigationevent.NavigationEventHandler
    public final void onBackCancelled() {
        this.h.handleOnBackCancelled();
    }

    @Override // androidx.navigationevent.NavigationEventHandler
    public final void onBackCompleted() {
        this.h.handleOnBackPressed();
    }

    @Override // androidx.navigationevent.NavigationEventHandler
    public final void onBackProgressed(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        this.h.handleOnBackProgressed(new BackEventCompat(navigationEvent));
    }

    @Override // androidx.navigationevent.NavigationEventHandler
    public final void onBackStarted(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        this.h.handleOnBackStarted(new BackEventCompat(navigationEvent));
    }
}
