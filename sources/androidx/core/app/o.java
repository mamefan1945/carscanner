package androidx.core.app;

import android.os.Build;
import android.widget.RemoteViews;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.eh1;
import defpackage.m71;
import defpackage.sf1;
import defpackage.tg1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o extends NotificationCompat.Style {
    @Override // androidx.core.app.NotificationCompat.Style
    public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        if (Build.VERSION.SDK_INT >= 24) {
            notificationBuilderWithBuilderAccessor.getBuilder().setStyle(m71.a());
        }
    }

    public final RemoteViews c(RemoteViews remoteViews, boolean z) {
        ArrayList arrayList;
        int iMin;
        int i = 0;
        RemoteViews remoteViewsApplyStandardTemplate = applyStandardTemplate(true, eh1.notification_template_custom_big, false);
        remoteViewsApplyStandardTemplate.removeAllViews(tg1.actions);
        ArrayList<NotificationCompat.Action> arrayList2 = this.mBuilder.mActions;
        if (arrayList2 == null) {
            arrayList = null;
        } else {
            ArrayList arrayList3 = new ArrayList();
            int size = arrayList2.size();
            int i2 = 0;
            while (i2 < size) {
                NotificationCompat.Action action = arrayList2.get(i2);
                i2++;
                NotificationCompat.Action action2 = action;
                if (!action2.isContextual()) {
                    arrayList3.add(action2);
                }
            }
            arrayList = arrayList3;
        }
        if (!z || arrayList == null || (iMin = Math.min(arrayList.size(), 3)) <= 0) {
            i = 8;
        } else {
            for (int i3 = 0; i3 < iMin; i3++) {
                NotificationCompat.Action action3 = (NotificationCompat.Action) arrayList.get(i3);
                boolean z2 = action3.actionIntent == null;
                RemoteViews remoteViews2 = new RemoteViews(this.mBuilder.mContext.getPackageName(), z2 ? eh1.notification_action_tombstone : eh1.notification_action);
                IconCompat iconCompat = action3.getIconCompat();
                if (iconCompat != null) {
                    remoteViews2.setImageViewBitmap(tg1.action_image, createColoredBitmap(iconCompat, sf1.notification_action_color_filter));
                }
                remoteViews2.setTextViewText(tg1.action_text, action3.title);
                if (!z2) {
                    remoteViews2.setOnClickPendingIntent(tg1.action_container, action3.actionIntent);
                }
                remoteViews2.setContentDescription(tg1.action_container, action3.title);
                remoteViewsApplyStandardTemplate.addView(tg1.actions, remoteViews2);
            }
        }
        remoteViewsApplyStandardTemplate.setViewVisibility(tg1.actions, i);
        remoteViewsApplyStandardTemplate.setViewVisibility(tg1.action_divider, i);
        buildIntoRemoteViews(remoteViewsApplyStandardTemplate, remoteViews);
        return remoteViewsApplyStandardTemplate;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final boolean displayCustomViewInline() {
        return true;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final String getClassName() {
        return "androidx.core.app.NotificationCompat$DecoratedCustomViewStyle";
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final RemoteViews makeBigContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        if (Build.VERSION.SDK_INT >= 24) {
            return null;
        }
        RemoteViews bigContentView = this.mBuilder.getBigContentView();
        if (bigContentView == null) {
            bigContentView = this.mBuilder.getContentView();
        }
        if (bigContentView == null) {
            return null;
        }
        return c(bigContentView, true);
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final RemoteViews makeContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        if (Build.VERSION.SDK_INT < 24 && this.mBuilder.getContentView() != null) {
            return c(this.mBuilder.getContentView(), false);
        }
        return null;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final RemoteViews makeHeadsUpContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        if (Build.VERSION.SDK_INT >= 24) {
            return null;
        }
        RemoteViews headsUpContentView = this.mBuilder.getHeadsUpContentView();
        RemoteViews contentView = headsUpContentView != null ? headsUpContentView : this.mBuilder.getContentView();
        if (headsUpContentView == null) {
            return null;
        }
        return c(contentView, true);
    }
}
