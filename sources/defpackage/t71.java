package defpackage;

import android.os.Bundle;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.time.LocalTime;
import java.time.temporal.ChronoUnit;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t71 extends u71 {
    public final LocalTime a;

    public t71(LocalTime localTime) {
        LocalTime localTimeT = wg0.t(localTime);
        ChronoUnit unused = ChronoUnit.SECONDS;
        this.a = localTimeT.truncatedTo(ChronoUnit.SECONDS);
    }

    @Override // defpackage.u71
    public final void a(Bundle bundle) {
        bundle.putLong(AppMeasurementSdk.ConditionalUserProperty.VALUE, this.a.toSecondOfDay());
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof t71)) {
            return false;
        }
        t71 t71Var = (t71) obj;
        if (this == t71Var) {
            return true;
        }
        return Objects.equals(this.a, t71Var.a);
    }

    public final int hashCode() {
        return Objects.hash(this.a);
    }

    public final String toString() {
        return t71.class.getSimpleName() + "{mValue=" + this.a + "}";
    }
}
