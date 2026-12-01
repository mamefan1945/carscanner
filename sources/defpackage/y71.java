package defpackage;

import android.app.Notification;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class y71 {
    public static void a(Notification.ProgressStyle progressStyle, List<z71> list) {
        Iterator<z71> it = list.iterator();
        while (it.hasNext()) {
            progressStyle.addProgressPoint(c(it.next()));
        }
    }

    public static void b(Notification.ProgressStyle progressStyle, List<a81> list) {
        Iterator<a81> it = list.iterator();
        while (it.hasNext()) {
            progressStyle.addProgressSegment(d(it.next()));
        }
    }

    public static Notification.ProgressStyle.Point c(z71 z71Var) {
        return x71.i(z71Var).setSemanticStyle(z71Var.d);
    }

    public static Notification.ProgressStyle.Segment d(a81 a81Var) {
        return x71.j(a81Var).setSemanticStyle(a81Var.d);
    }
}
