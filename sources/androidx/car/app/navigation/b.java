package androidx.car.app.navigation;

import androidx.car.app.CarContext;
import androidx.car.app.HostDispatcher;
import androidx.lifecycle.Lifecycle;
import defpackage.bv0;
import defpackage.c40;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements bv0 {
    public final INavigationManager.Stub a;

    public b(CarContext carContext, HostDispatcher hostDispatcher, Lifecycle lifecycle) {
        Objects.requireNonNull(hostDispatcher);
        this.a = new NavigationManager$1(this, lifecycle);
        lifecycle.addObserver(new c40(this, lifecycle, (byte) 2));
    }
}
