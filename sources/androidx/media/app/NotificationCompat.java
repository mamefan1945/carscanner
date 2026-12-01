package androidx.media.app;

import android.app.Notification;
import android.app.PendingIntent;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.support.v4.media.session.MediaSessionCompat;
import android.widget.RemoteViews;
import androidx.core.app.NotificationBuilderWithBuilderAccessor;
import defpackage.d1;
import defpackage.fh1;
import defpackage.i71;
import defpackage.jj1;
import defpackage.tf1;
import defpackage.y0;
import defpackage.zg1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class NotificationCompat {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static class DecoratedMediaCustomViewStyle extends MediaStyle {
        @Override // androidx.media.app.NotificationCompat.MediaStyle, androidx.core.app.NotificationCompat.Style
        public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            int i = Build.VERSION.SDK_INT;
            if (i >= 34) {
                Notification.Builder builder = notificationBuilderWithBuilderAccessor.getBuilder();
                Notification.MediaStyle mediaStyleD = d1.d();
                y0.s(mediaStyleD, this.f, this.g, this.h, Boolean.valueOf(this.i));
                i71.a(mediaStyleD, this.d, this.e);
                builder.setStyle(mediaStyleD);
                return;
            }
            if (i < 24) {
                super.apply(notificationBuilderWithBuilderAccessor);
                return;
            }
            Notification.Builder builder2 = notificationBuilderWithBuilderAccessor.getBuilder();
            Notification.MediaStyle mediaStyleD2 = d1.d();
            i71.a(mediaStyleD2, this.d, this.e);
            builder2.setStyle(mediaStyleD2);
        }

        public final void e(RemoteViews remoteViews) {
            int color = this.mBuilder.getColor();
            androidx.core.app.NotificationCompat.Builder builder = this.mBuilder;
            remoteViews.setInt(zg1.status_bar_latest_event_content, "setBackgroundColor", color != 0 ? builder.getColor() : builder.mContext.getResources().getColor(tf1.notification_material_background_media_default_color));
        }

        @Override // androidx.media.app.NotificationCompat.MediaStyle, androidx.core.app.NotificationCompat.Style
        public final RemoteViews makeBigContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            if (Build.VERSION.SDK_INT >= 24) {
                return null;
            }
            RemoteViews bigContentView = this.mBuilder.getBigContentView();
            androidx.core.app.NotificationCompat.Builder builder = this.mBuilder;
            RemoteViews bigContentView2 = bigContentView != null ? builder.getBigContentView() : builder.getContentView();
            if (bigContentView2 == null) {
                return null;
            }
            RemoteViews remoteViewsC = c();
            buildIntoRemoteViews(remoteViewsC, bigContentView2);
            e(remoteViewsC);
            return remoteViewsC;
        }

        @Override // androidx.media.app.NotificationCompat.MediaStyle, androidx.core.app.NotificationCompat.Style
        public final RemoteViews makeContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            if (Build.VERSION.SDK_INT < 24) {
                boolean z = this.mBuilder.getContentView() != null;
                if (z || this.mBuilder.getBigContentView() != null) {
                    RemoteViews remoteViewsApplyStandardTemplate = applyStandardTemplate(false, this.mBuilder.getContentView() != null ? fh1.notification_template_media_custom : fh1.notification_template_media, true);
                    int size = this.mBuilder.mActions.size();
                    int[] iArr = this.d;
                    int iMin = iArr == null ? 0 : Math.min(iArr.length, 3);
                    remoteViewsApplyStandardTemplate.removeAllViews(zg1.media_actions);
                    if (iMin > 0) {
                        for (int i = 0; i < iMin; i++) {
                            if (i >= size) {
                                jj1.k("setShowActionsInCompactView: action %d out of bounds (max %d)", new Object[]{Integer.valueOf(i), Integer.valueOf(size - 1)});
                                return null;
                            }
                            remoteViewsApplyStandardTemplate.addView(zg1.media_actions, d(this.mBuilder.mActions.get(this.d[i])));
                        }
                    }
                    remoteViewsApplyStandardTemplate.setViewVisibility(zg1.end_padder, 0);
                    remoteViewsApplyStandardTemplate.setViewVisibility(zg1.cancel_action, 8);
                    if (z) {
                        buildIntoRemoteViews(remoteViewsApplyStandardTemplate, this.mBuilder.getContentView());
                    }
                    e(remoteViewsApplyStandardTemplate);
                    return remoteViewsApplyStandardTemplate;
                }
            }
            return null;
        }

        @Override // androidx.core.app.NotificationCompat.Style
        public final RemoteViews makeHeadsUpContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            if (Build.VERSION.SDK_INT >= 24) {
                return null;
            }
            RemoteViews headsUpContentView = this.mBuilder.getHeadsUpContentView();
            androidx.core.app.NotificationCompat.Builder builder = this.mBuilder;
            RemoteViews headsUpContentView2 = headsUpContentView != null ? builder.getHeadsUpContentView() : builder.getContentView();
            if (headsUpContentView2 == null) {
                return null;
            }
            RemoteViews remoteViewsC = c();
            buildIntoRemoteViews(remoteViewsC, headsUpContentView2);
            e(remoteViewsC);
            return remoteViewsC;
        }
    }

    private NotificationCompat() {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static class MediaStyle extends androidx.core.app.NotificationCompat.Style {
        public MediaSessionCompat.Token e;
        public CharSequence f;
        public int g;
        public PendingIntent h;
        public int[] d = null;
        public boolean i = false;

        public MediaStyle(androidx.core.app.NotificationCompat.Builder builder) {
            setBuilder(builder);
        }

        public static MediaSessionCompat.Token getMediaSession(Notification notification) {
            Parcelable parcelable;
            Bundle extras = androidx.core.app.NotificationCompat.getExtras(notification);
            if (extras == null || (parcelable = extras.getParcelable(androidx.core.app.NotificationCompat.EXTRA_MEDIA_SESSION)) == null) {
                return null;
            }
            return MediaSessionCompat.Token.fromToken(parcelable);
        }

        @Override // androidx.core.app.NotificationCompat.Style
        public void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            if (Build.VERSION.SDK_INT < 34) {
                Notification.Builder builder = notificationBuilderWithBuilderAccessor.getBuilder();
                Notification.MediaStyle mediaStyle = new Notification.MediaStyle();
                i71.a(mediaStyle, this.d, this.e);
                builder.setStyle(mediaStyle);
                return;
            }
            Notification.Builder builder2 = notificationBuilderWithBuilderAccessor.getBuilder();
            Notification.MediaStyle mediaStyle2 = new Notification.MediaStyle();
            y0.s(mediaStyle2, this.f, this.g, this.h, Boolean.valueOf(this.i));
            i71.a(mediaStyle2, this.d, this.e);
            builder2.setStyle(mediaStyle2);
        }

        public final RemoteViews c() {
            int iMin = Math.min(this.mBuilder.mActions.size(), 5);
            RemoteViews remoteViewsApplyStandardTemplate = applyStandardTemplate(false, iMin <= 3 ? fh1.notification_template_big_media_narrow_custom : fh1.notification_template_big_media_custom, false);
            remoteViewsApplyStandardTemplate.removeAllViews(zg1.media_actions);
            if (iMin > 0) {
                for (int i = 0; i < iMin; i++) {
                    remoteViewsApplyStandardTemplate.addView(zg1.media_actions, d(this.mBuilder.mActions.get(i)));
                }
            }
            remoteViewsApplyStandardTemplate.setViewVisibility(zg1.cancel_action, 8);
            return remoteViewsApplyStandardTemplate;
        }

        public final RemoteViews d(androidx.core.app.NotificationCompat.Action action) {
            boolean z = action.getActionIntent() == null;
            RemoteViews remoteViews = new RemoteViews(this.mBuilder.mContext.getPackageName(), fh1.notification_media_action);
            int i = zg1.action0;
            remoteViews.setImageViewResource(i, action.getIcon());
            if (!z) {
                remoteViews.setOnClickPendingIntent(i, action.getActionIntent());
            }
            remoteViews.setContentDescription(i, action.getTitle());
            return remoteViews;
        }

        @Override // androidx.core.app.NotificationCompat.Style
        public RemoteViews makeBigContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            return null;
        }

        @Override // androidx.core.app.NotificationCompat.Style
        public RemoteViews makeContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            return null;
        }

        public MediaStyle setMediaSession(MediaSessionCompat.Token token) {
            this.e = token;
            return this;
        }

        public MediaStyle setRemotePlaybackInfo(CharSequence charSequence, int i, PendingIntent pendingIntent) {
            this.f = charSequence;
            this.g = i;
            this.h = pendingIntent;
            this.i = true;
            return this;
        }

        public MediaStyle setShowActionsInCompactView(int... iArr) {
            this.d = iArr;
            return this;
        }

        public MediaStyle() {
        }

        public MediaStyle setCancelButtonIntent(PendingIntent pendingIntent) {
            return this;
        }

        public MediaStyle setShowCancelButton(boolean z) {
            return this;
        }
    }
}
