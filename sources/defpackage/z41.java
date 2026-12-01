package defpackage;

import androidx.navigationevent.NavigationEvent;
import androidx.navigationevent.NavigationEventTransitionState;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z41 extends NavigationEventTransitionState {
    public final NavigationEvent a;
    public final int b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public z41(NavigationEvent navigationEvent, int i) {
        super(0);
        navigationEvent.getClass();
        this.a = navigationEvent;
        this.b = i;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || z41.class != obj.getClass()) {
            return false;
        }
        z41 z41Var = (z41) obj;
        return this.b == z41Var.b && im0.c(this.a, z41Var.a);
    }

    public final int hashCode() {
        return this.a.hashCode() + (this.b * 31);
    }

    public final String toString() {
        return "InProgress(latestEvent=" + this.a + ", direction=" + this.b + ')';
    }
}
