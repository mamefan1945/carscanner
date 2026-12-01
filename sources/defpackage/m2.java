package defpackage;

import android.app.Activity;
import android.app.Notification;
import android.app.job.JobParameters;
import android.content.ClipData;
import android.graphics.Path;
import android.location.Location;
import android.util.Pair;
import android.view.ContentInfo;
import android.view.DisplayCutout;
import androidx.core.view.ContentInfoCompat;
import androidx.work.WorkInfo;
import androidx.work.impl.background.systemjob.SystemJobService;
import java.util.Objects;
import java.util.function.Predicate;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class m2 {
    public static Path a(DisplayCutout displayCutout) {
        return displayCutout.getCutoutPath();
    }

    public static int b(JobParameters jobParameters) {
        int stopReason = jobParameters.getStopReason();
        String str = SystemJobService.e;
        switch (stopReason) {
            case 0:
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 8:
            case 9:
            case 10:
            case 11:
            case 12:
            case 13:
            case 14:
            case 15:
                return stopReason;
            default:
                return WorkInfo.STOP_REASON_UNKNOWN;
        }
    }

    public static boolean c(Activity activity) {
        return activity.isLaunchedFromBubble();
    }

    public static boolean d(Location location) {
        return location.isMock();
    }

    public static Pair e(ContentInfo contentInfo, final Predicate predicate) {
        ClipData clip = contentInfo.getClip();
        if (clip.getItemCount() == 1) {
            boolean zTest = predicate.test(clip.getItemAt(0));
            ContentInfo contentInfo2 = zTest ? contentInfo : null;
            if (zTest) {
                contentInfo = null;
            }
            return Pair.create(contentInfo2, contentInfo);
        }
        Objects.requireNonNull(predicate);
        Pair<ClipData, ClipData> pairPartition = ContentInfoCompat.partition(clip, (androidx.core.util.Predicate<ClipData.Item>) new androidx.core.util.Predicate() { // from class: js
            @Override // androidx.core.util.Predicate
            public final androidx.core.util.Predicate and(androidx.core.util.Predicate predicate2) {
                Objects.requireNonNull(predicate2);
                return new pc1(this, predicate2, (byte) 1);
            }

            @Override // androidx.core.util.Predicate
            public final androidx.core.util.Predicate negate() {
                return new o2(this, (byte) 13);
            }

            @Override // androidx.core.util.Predicate
            public final androidx.core.util.Predicate or(androidx.core.util.Predicate predicate2) {
                Objects.requireNonNull(predicate2);
                return new pc1(this, predicate2, (byte) 0);
            }

            @Override // androidx.core.util.Predicate
            public final boolean test(Object obj) {
                return predicate.test((ClipData.Item) obj);
            }
        });
        if (pairPartition.first == null) {
            return Pair.create(null, contentInfo);
        }
        return pairPartition.second == null ? Pair.create(contentInfo, null) : Pair.create(new ContentInfo.Builder(contentInfo).setClip((ClipData) pairPartition.first).build(), new ContentInfo.Builder(contentInfo).setClip((ClipData) pairPartition.second).build());
    }

    public static void f(Notification.Action.Builder builder, boolean z) {
        builder.setAuthenticationRequired(z);
    }

    public static void g(Notification.Builder builder, int i) {
        builder.setForegroundServiceBehavior(i);
    }
}
