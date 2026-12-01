package androidx.core.app;

import android.app.Notification;
import android.app.PendingIntent;
import android.content.Context;
import android.graphics.drawable.Icon;
import android.os.Build;
import android.os.Bundle;
import android.text.TextUtils;
import android.widget.RemoteViews;
import androidx.core.content.LocusIdCompat;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.b81;
import defpackage.d1;
import defpackage.dg1;
import defpackage.e1;
import defpackage.jb;
import defpackage.l2;
import defpackage.lh1;
import defpackage.m2;
import defpackage.sf1;
import defpackage.ua;
import defpackage.z0;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z implements NotificationBuilderWithBuilderAccessor {
    public final Context a;
    public final Notification.Builder b;
    public final NotificationCompat.Builder c;
    public final RemoteViews d;
    public final RemoteViews e;
    public final Bundle f = new Bundle();
    public final int g;
    public final RemoteViews h;

    /* JADX WARN: Code duplicated, block: B:150:0x043e  */
    public z(NotificationCompat.Builder builder) {
        Notification.Builder builder2;
        ArrayList<String> arrayList;
        int i;
        int i2;
        int i3;
        Bundle[] bundleArr;
        NotificationCompat.Action actionC;
        int i4;
        this.c = builder;
        Context context = builder.mContext;
        ArrayList arrayList2 = builder.a;
        this.a = context;
        if (Build.VERSION.SDK_INT >= 26) {
            builder2 = e1.f(context, builder.J);
            this.b = builder2;
        } else {
            builder2 = new Notification.Builder(builder.mContext);
            this.b = builder2;
        }
        Notification notification = builder.S;
        builder2.setWhen(notification.when).setSmallIcon(notification.icon, notification.iconLevel).setContent(notification.contentView).setTicker(notification.tickerText, builder.g).setVibrate(notification.vibrate).setLights(notification.ledARGB, notification.ledOnMS, notification.ledOffMS).setOngoing((notification.flags & 2) != 0).setOnlyAlertOnce((notification.flags & 8) != 0).setAutoCancel((notification.flags & 16) != 0).setDefaults(notification.defaults).setContentTitle(builder.b).setContentText(builder.c).setContentInfo(builder.i).setContentIntent(builder.e).setDeleteIntent(notification.deleteIntent).setFullScreenIntent(builder.f, (notification.flags & 128) != 0).setNumber(builder.j).setProgress(builder.s, builder.t, builder.u);
        IconCompat iconCompat = builder.h;
        builder2.setLargeIcon(iconCompat == null ? null : iconCompat.toIcon(context));
        builder2.setSubText(builder.p).setUsesChronometer(builder.m).setPriority(builder.k);
        NotificationCompat.Style style = builder.o;
        if (style instanceof n) {
            n nVar = (n) style;
            int i5 = dg1.ic_call_decline;
            PendingIntent pendingIntent = nVar.g;
            Integer num = nVar.k;
            NotificationCompat.Action actionC2 = pendingIntent == null ? nVar.c(i5, lh1.call_notification_hang_up_action, num, sf1.call_notification_decline_color, nVar.h) : nVar.c(i5, lh1.call_notification_decline_action, num, sf1.call_notification_decline_color, pendingIntent);
            int i6 = dg1.ic_call_answer_video;
            int i7 = dg1.ic_call_answer;
            PendingIntent pendingIntent2 = nVar.f;
            if (pendingIntent2 == null) {
                actionC = null;
            } else {
                boolean z = nVar.i;
                actionC = nVar.c(z ? i6 : i7, z ? lh1.call_notification_answer_video_action : lh1.call_notification_answer_action, nVar.j, sf1.call_notification_answer_color, pendingIntent2);
            }
            ArrayList arrayList3 = new ArrayList(3);
            arrayList3.add(actionC2);
            ArrayList<NotificationCompat.Action> arrayList4 = nVar.mBuilder.mActions;
            if (arrayList4 != null) {
                int size = arrayList4.size();
                i4 = 2;
                int i8 = 0;
                while (i8 < size) {
                    NotificationCompat.Action action = arrayList4.get(i8);
                    i8++;
                    NotificationCompat.Action action2 = action;
                    if (action2.isContextual()) {
                        arrayList3.add(action2);
                    } else if (!action2.getExtras().getBoolean("key_action_priority")) {
                        arrayList3.add(action2);
                        i4--;
                    }
                    if (actionC != null && i4 == 1) {
                        arrayList3.add(actionC);
                        i4--;
                    }
                }
            } else {
                i4 = 2;
            }
            if (actionC != null && i4 >= 1) {
                arrayList3.add(actionC);
            }
            int size2 = arrayList3.size();
            int i9 = 0;
            while (i9 < size2) {
                Object obj = arrayList3.get(i9);
                i9++;
                a((NotificationCompat.Action) obj);
            }
        } else {
            ArrayList<NotificationCompat.Action> arrayList5 = builder.mActions;
            int size3 = arrayList5.size();
            int i10 = 0;
            while (i10 < size3) {
                NotificationCompat.Action action3 = arrayList5.get(i10);
                i10++;
                a(action3);
            }
        }
        Bundle bundle = builder.C;
        if (bundle != null) {
            this.f.putAll(bundle);
        }
        this.d = builder.G;
        this.e = builder.H;
        this.b.setShowWhen(builder.l);
        this.b.setLocalOnly(builder.y);
        this.b.setGroup(builder.v);
        this.b.setSortKey(builder.x);
        this.b.setGroupSummary(builder.w);
        this.g = builder.O;
        this.b.setCategory(builder.B);
        this.b.setColor(builder.D);
        this.b.setVisibility(builder.E);
        this.b.setPublicVersion(builder.F);
        this.b.setSound(notification.sound, notification.audioAttributes);
        if (Build.VERSION.SDK_INT < 28) {
            ArrayList<Person> arrayList6 = builder.mPersonList;
            if (arrayList6 == null) {
                arrayList = null;
            } else {
                arrayList = new ArrayList<>(arrayList6.size());
                int size4 = arrayList6.size();
                int i11 = 0;
                while (i11 < size4) {
                    Person person = arrayList6.get(i11);
                    i11++;
                    arrayList.add(person.resolveToLegacyUri());
                }
            }
            ArrayList<String> arrayList7 = builder.mPeople;
            if (arrayList == null) {
                arrayList = arrayList7;
            } else if (arrayList7 != null) {
                jb jbVar = new jb(arrayList7.size() + arrayList.size());
                jbVar.addAll(arrayList);
                jbVar.addAll(arrayList7);
                arrayList = new ArrayList<>(jbVar);
            }
        } else {
            arrayList = builder.mPeople;
        }
        if (arrayList != null && !arrayList.isEmpty()) {
            int size5 = arrayList.size();
            int i12 = 0;
            while (i12 < size5) {
                String str = arrayList.get(i12);
                i12++;
                this.b.addPerson(str);
            }
        }
        this.h = builder.I;
        if (arrayList2.size() > 0) {
            Bundle bundle2 = builder.getExtras().getBundle("android.car.EXTENSIONS");
            bundle2 = bundle2 == null ? new Bundle() : bundle2;
            Bundle bundle3 = new Bundle(bundle2);
            Bundle bundle4 = new Bundle();
            int i13 = 0;
            while (i13 < arrayList2.size()) {
                String string = Integer.toString(i13);
                NotificationCompat.Action action4 = (NotificationCompat.Action) arrayList2.get(i13);
                Bundle bundle5 = new Bundle();
                IconCompat iconCompat2 = action4.getIconCompat();
                bundle5.putInt("icon", iconCompat2 != null ? iconCompat2.getResId() : 0);
                bundle5.putCharSequence("title", action4.getTitle());
                bundle5.putParcelable("actionIntent", action4.getActionIntent());
                Bundle bundle6 = action4.getExtras() != null ? new Bundle(action4.getExtras()) : new Bundle();
                bundle6.putBoolean("android.support.allowGeneratedReplies", action4.getAllowGeneratedReplies());
                bundle5.putBundle("extras", bundle6);
                RemoteInput[] remoteInputs = action4.getRemoteInputs();
                if (remoteInputs == null) {
                    bundleArr = null;
                } else {
                    bundleArr = new Bundle[remoteInputs.length];
                    int i14 = 0;
                    while (i14 < remoteInputs.length) {
                        RemoteInput remoteInput = remoteInputs[i14];
                        Bundle bundle7 = new Bundle();
                        RemoteInput[] remoteInputArr = remoteInputs;
                        int i15 = i14;
                        bundle7.putString("resultKey", remoteInput.getResultKey());
                        bundle7.putCharSequence("label", remoteInput.getLabel());
                        bundle7.putCharSequenceArray("choices", remoteInput.getChoices());
                        bundle7.putBoolean("allowFreeFormInput", remoteInput.getAllowFreeFormInput());
                        bundle7.putBundle("extras", remoteInput.getExtras());
                        Set<String> allowedDataTypes = remoteInput.getAllowedDataTypes();
                        if (allowedDataTypes != null && !allowedDataTypes.isEmpty()) {
                            ArrayList<String> arrayList8 = new ArrayList<>(allowedDataTypes.size());
                            for (Iterator<String> it = allowedDataTypes.iterator(); it.hasNext(); it = it) {
                                arrayList8.add(it.next());
                            }
                            bundle7.putStringArrayList("allowedDataTypes", arrayList8);
                        }
                        bundleArr[i15] = bundle7;
                        i14 = i15 + 1;
                        remoteInputs = remoteInputArr;
                    }
                }
                bundle5.putParcelableArray("remoteInputs", bundleArr);
                bundle5.putBoolean("showsUserInterface", action4.getShowsUserInterface());
                bundle5.putInt("semanticAction", action4.getSemanticAction());
                bundle4.putBundle(string, bundle5);
                i13++;
                arrayList2 = arrayList2;
            }
            bundle2.putBundle("invisible_actions", bundle4);
            bundle3.putBundle("invisible_actions", bundle4);
            builder.getExtras().putBundle("android.car.EXTENSIONS", bundle2);
            this.f.putBundle("android.car.EXTENSIONS", bundle3);
        }
        Icon icon = builder.U;
        if (icon != null) {
            this.b.setSmallIcon(icon);
        }
        int i16 = Build.VERSION.SDK_INT;
        if (i16 >= 24) {
            this.b.setExtras(builder.C);
            d1.D(this.b, builder.r);
            RemoteViews remoteViews = builder.G;
            if (remoteViews != null) {
                d1.A(this.b, remoteViews);
            }
            RemoteViews remoteViews2 = builder.H;
            if (remoteViews2 != null) {
                d1.z(this.b, remoteViews2);
            }
            RemoteViews remoteViews3 = builder.I;
            if (remoteViews3 != null) {
                d1.B(this.b, remoteViews3);
            }
        }
        if (i16 >= 26) {
            e1.T(this.b, builder.K);
            e1.a0(this.b, builder.q);
            e1.c0(this.b, builder.L);
            e1.d0(this.b, builder.N);
            e1.W(this.b, builder.O);
            if (builder.A) {
                e1.U(this.b, builder.z);
            }
            if (TextUtils.isEmpty(builder.J)) {
                i = 0;
            } else {
                i = 0;
                this.b.setSound(null).setDefaults(0).setLights(0, 0, 0).setVibrate(null);
            }
        } else {
            i = 0;
        }
        if (i16 >= 28) {
            ArrayList<Person> arrayList9 = builder.mPersonList;
            int size6 = arrayList9.size();
            int i17 = i;
            while (i17 < size6) {
                Person person2 = arrayList9.get(i17);
                i17++;
                l2.a(this.b, person2.toAndroidPerson());
            }
        }
        int i18 = Build.VERSION.SDK_INT;
        if (i18 >= 29) {
            ua.x(this.b, builder.Q);
            ua.y(this.b, NotificationCompat.BubbleMetadata.toPlatform(builder.R));
            LocusIdCompat locusIdCompat = builder.M;
            if (locusIdCompat != null) {
                ua.B(this.b, locusIdCompat.toLocusId());
            }
        }
        if (i18 >= 31 && (i3 = builder.P) != 0) {
            m2.g(this.b, i3);
        }
        if (i18 >= 36) {
            z0.l(this.b, builder.d);
        }
        if (builder.T) {
            if (this.c.w) {
                i2 = 2;
                this.g = 2;
            } else {
                i2 = 1;
                this.g = 1;
            }
            int i19 = i2;
            this.b.setVibrate(null);
            this.b.setSound(null);
            int i20 = notification.defaults & (-4);
            notification.defaults = i20;
            this.b.setDefaults(i20);
            if (i18 >= 26) {
                if (TextUtils.isEmpty(this.c.v)) {
                    this.b.setGroup(NotificationCompat.GROUP_KEY_SILENT);
                }
                e1.W(this.b, i19);
            }
        }
    }

    public static void c(Notification notification) {
        notification.sound = null;
        notification.vibrate = null;
        notification.defaults &= -4;
    }

    public final void a(NotificationCompat.Action action) {
        IconCompat iconCompat = action.getIconCompat();
        Notification.Action.Builder builder = new Notification.Action.Builder(iconCompat != null ? iconCompat.toIcon() : null, action.getTitle(), action.getActionIntent());
        if (action.getRemoteInputs() != null) {
            for (android.app.RemoteInput remoteInput : RemoteInput.a(action.getRemoteInputs())) {
                builder.addRemoteInput(remoteInput);
            }
        }
        Bundle bundle = action.getExtras() != null ? new Bundle(action.getExtras()) : new Bundle();
        bundle.putBoolean("android.support.allowGeneratedReplies", action.getAllowGeneratedReplies());
        int i = Build.VERSION.SDK_INT;
        if (i >= 24) {
            d1.y(builder, action.getAllowGeneratedReplies());
        }
        bundle.putInt("android.support.action.semanticAction", action.getSemanticAction());
        if (i >= 28) {
            l2.G(builder, action.getSemanticAction());
        }
        if (i >= 29) {
            ua.z(builder, action.isContextual());
        }
        if (i >= 31) {
            m2.f(builder, action.isAuthenticationRequired());
        }
        if (i >= 37) {
            b81.a(builder, action.getEmphasisHint());
            b81.b(builder, action.getStyleHint());
        }
        bundle.putBoolean("android.support.action.showsUserInterface", action.getShowsUserInterface());
        builder.addExtras(bundle);
        this.b.addAction(builder.build());
    }

    public final Notification b() {
        Notification notificationBuild;
        Bundle extras;
        RemoteViews remoteViewsMakeHeadsUpContentView;
        RemoteViews remoteViewsMakeBigContentView;
        NotificationCompat.Builder builder = this.c;
        NotificationCompat.Style style = builder.o;
        if (style != null) {
            style.apply(this);
        }
        RemoteViews remoteViewsMakeContentView = style != null ? style.makeContentView(this) : null;
        int i = Build.VERSION.SDK_INT;
        Notification.Builder builder2 = this.b;
        if (i >= 26) {
            notificationBuild = builder2.build();
        } else {
            int i2 = this.g;
            if (i >= 24) {
                notificationBuild = builder2.build();
                if (i2 != 0) {
                    if (notificationBuild.getGroup() != null && (notificationBuild.flags & 512) != 0 && i2 == 2) {
                        c(notificationBuild);
                    }
                    if (notificationBuild.getGroup() != null && (notificationBuild.flags & 512) == 0 && i2 == 1) {
                        c(notificationBuild);
                    }
                }
            } else {
                builder2.setExtras(this.f);
                notificationBuild = builder2.build();
                RemoteViews remoteViews = this.d;
                if (remoteViews != null) {
                    notificationBuild.contentView = remoteViews;
                }
                RemoteViews remoteViews2 = this.e;
                if (remoteViews2 != null) {
                    notificationBuild.bigContentView = remoteViews2;
                }
                RemoteViews remoteViews3 = this.h;
                if (remoteViews3 != null) {
                    notificationBuild.headsUpContentView = remoteViews3;
                }
                if (i2 != 0) {
                    if (notificationBuild.getGroup() != null && (notificationBuild.flags & 512) != 0 && i2 == 2) {
                        c(notificationBuild);
                    }
                    if (notificationBuild.getGroup() != null && (notificationBuild.flags & 512) == 0 && i2 == 1) {
                        c(notificationBuild);
                    }
                }
            }
        }
        if (remoteViewsMakeContentView != null) {
            notificationBuild.contentView = remoteViewsMakeContentView;
        } else {
            RemoteViews remoteViews4 = builder.G;
            if (remoteViews4 != null) {
                notificationBuild.contentView = remoteViews4;
            }
        }
        if (style != null && (remoteViewsMakeBigContentView = style.makeBigContentView(this)) != null) {
            notificationBuild.bigContentView = remoteViewsMakeBigContentView;
        }
        if (style != null && (remoteViewsMakeHeadsUpContentView = builder.o.makeHeadsUpContentView(this)) != null) {
            notificationBuild.headsUpContentView = remoteViewsMakeHeadsUpContentView;
        }
        if (style != null && (extras = NotificationCompat.getExtras(notificationBuild)) != null) {
            style.addCompatExtras(extras);
        }
        return notificationBuild;
    }

    @Override // androidx.core.app.NotificationBuilderWithBuilderAccessor
    public final Notification.Builder getBuilder() {
        return this.b;
    }
}
