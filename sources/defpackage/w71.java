package defpackage;

import android.app.Notification;
import androidx.core.app.s;
import androidx.core.app.t;
import androidx.core.app.u;
import androidx.core.app.v;
import androidx.core.app.w;
import java.time.Duration;
import java.time.Instant;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class w71 {
    private static Notification.Metric b(v vVar) {
        return new Notification.Metric(c(vVar.a), vVar.b, vVar.c);
    }

    private static Notification.Metric.MetricValue c(u71 u71Var) {
        if (u71Var instanceof v71) {
            v71 v71Var = (v71) u71Var;
            boolean z = v71Var.d;
            int i = v71Var.e;
            Instant instant = v71Var.a;
            if (instant != null) {
                return z ? Notification.Metric.TimeDifference.forTimer(instant, i) : Notification.Metric.TimeDifference.forStopwatch(instant, i);
            }
            Long l = v71Var.b;
            if (l != null) {
                return z ? Notification.Metric.TimeDifference.forTimer(l.longValue(), i) : Notification.Metric.TimeDifference.forStopwatch(l.longValue(), i);
            }
            Duration duration = v71Var.c;
            if (duration != null) {
                return z ? Notification.Metric.TimeDifference.forPausedTimer(duration, i) : Notification.Metric.TimeDifference.forPausedStopwatch(duration, i);
            }
            v20.k(v71Var, "Unexpected TimeDifference: ");
            return null;
        }
        if (u71Var instanceof s71) {
            s71 s71Var = (s71) u71Var;
            return new Notification.Metric.FixedDate(s71Var.a, s71Var.b);
        }
        if (u71Var instanceof s) {
            s sVar = (s) u71Var;
            return new Notification.Metric.FixedFloat(sVar.a, sVar.b, sVar.c, sVar.d);
        }
        if (u71Var instanceof t) {
            t tVar = (t) u71Var;
            return new Notification.Metric.FixedInt(tVar.a, tVar.b);
        }
        if (u71Var instanceof u) {
            u uVar = (u) u71Var;
            return new Notification.Metric.FixedText(uVar.a, uVar.b);
        }
        if (u71Var instanceof t71) {
            return new Notification.Metric.FixedTime(((t71) u71Var).a);
        }
        v20.k(u71Var, "Unexpected MetricValue: ");
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static Notification.Style d(w wVar) {
        Notification.MetricStyle metricStyle = new Notification.MetricStyle();
        ArrayList arrayList = wVar.d;
        Iterator it = Collections.unmodifiableList(arrayList).iterator();
        while (it.hasNext()) {
            metricStyle.addMetric(b((v) it.next()));
        }
        List listUnmodifiableList = Collections.unmodifiableList(arrayList);
        int i = wVar.e;
        metricStyle.setCriticalMetric(listUnmodifiableList.indexOf((i < 0 || i >= arrayList.size()) ? null : (v) arrayList.get(wVar.e)));
        return metricStyle;
    }
}
