package androidx.car.app.navigation;

import androidx.car.app.IOnDoneCallback;
import androidx.car.app.utils.f;
import androidx.lifecycle.Lifecycle;
import defpackage.h22;
import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class NavigationManager$1 extends INavigationManager.Stub {
    final /* synthetic */ b this$0;
    final /* synthetic */ Lifecycle val$lifecycle;

    public NavigationManager$1(b bVar, Lifecycle lifecycle) {
        this.this$0 = bVar;
        this.val$lifecycle = lifecycle;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public Object lambda$onStopNavigation$0() {
        this.this$0.getClass();
        h22.a();
        return null;
    }

    @Override // androidx.car.app.navigation.INavigationManager
    public void onStopNavigation(IOnDoneCallback iOnDoneCallback) {
        f.c(this.val$lifecycle, iOnDoneCallback, "onStopNavigation", new rk1() { // from class: androidx.car.app.navigation.a
            @Override // defpackage.rk1
            public final Object a() {
                return this.a.lambda$onStopNavigation$0();
            }
        });
    }
}
