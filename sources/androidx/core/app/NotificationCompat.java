package androidx.core.app;

import android.app.Notification;
import android.app.PendingIntent;
import android.content.Context;
import android.content.LocusId;
import android.content.res.Resources;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffColorFilter;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.Icon;
import android.media.AudioAttributes;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.os.SystemClock;
import android.text.Annotation;
import android.text.ParcelableSpan;
import android.widget.RemoteViews;
import androidx.annotation.ReplaceWith;
import androidx.core.content.LocusIdCompat;
import androidx.core.content.pm.ShortcutInfoCompat;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.bh1;
import defpackage.d1;
import defpackage.dg1;
import defpackage.dx;
import defpackage.e1;
import defpackage.jj1;
import defpackage.l2;
import defpackage.lh1;
import defpackage.mp0;
import defpackage.tg1;
import defpackage.ua;
import defpackage.vd;
import defpackage.xf1;
import defpackage.z0;
import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NotificationCompat {
    public static final int BADGE_ICON_LARGE = 2;
    public static final int BADGE_ICON_NONE = 0;
    public static final int BADGE_ICON_SMALL = 1;
    public static final String CATEGORY_ALARM = "alarm";
    public static final String CATEGORY_CALL = "call";
    public static final String CATEGORY_EMAIL = "email";
    public static final String CATEGORY_ERROR = "err";
    public static final String CATEGORY_EVENT = "event";
    public static final String CATEGORY_LOCATION_SHARING = "location_sharing";
    public static final String CATEGORY_MESSAGE = "msg";
    public static final String CATEGORY_MISSED_CALL = "missed_call";
    public static final String CATEGORY_NAVIGATION = "navigation";
    public static final String CATEGORY_PROGRESS = "progress";
    public static final String CATEGORY_PROMO = "promo";
    public static final String CATEGORY_RECOMMENDATION = "recommendation";
    public static final String CATEGORY_REMINDER = "reminder";
    public static final String CATEGORY_SERVICE = "service";
    public static final String CATEGORY_SOCIAL = "social";
    public static final String CATEGORY_STATUS = "status";
    public static final String CATEGORY_STOPWATCH = "stopwatch";
    public static final String CATEGORY_SYSTEM = "sys";
    public static final String CATEGORY_TRANSPORT = "transport";
    public static final String CATEGORY_VOICEMAIL = "voicemail";
    public static final String CATEGORY_WORKOUT = "workout";
    public static final int COLOR_DEFAULT = 0;
    public static final int DEFAULT_ALL = -1;
    public static final int DEFAULT_LIGHTS = 4;
    public static final int DEFAULT_SOUND = 1;
    public static final int DEFAULT_VIBRATE = 2;
    public static final String EXTRA_ANSWER_COLOR = "android.answerColor";
    public static final String EXTRA_ANSWER_INTENT = "android.answerIntent";
    public static final String EXTRA_AUDIO_CONTENTS_URI = "android.audioContents";
    public static final String EXTRA_BACKGROUND_IMAGE_URI = "android.backgroundImageUri";
    public static final String EXTRA_BIG_TEXT = "android.bigText";
    public static final String EXTRA_CALL_IS_VIDEO = "android.callIsVideo";
    public static final String EXTRA_CALL_PERSON = "android.callPerson";
    public static final String EXTRA_CALL_PERSON_COMPAT = "android.callPersonCompat";
    public static final String EXTRA_CALL_TYPE = "android.callType";
    public static final String EXTRA_CHANNEL_GROUP_ID = "android.intent.extra.CHANNEL_GROUP_ID";
    public static final String EXTRA_CHANNEL_ID = "android.intent.extra.CHANNEL_ID";
    public static final String EXTRA_CHRONOMETER_COUNT_DOWN = "android.chronometerCountDown";
    public static final String EXTRA_COLORIZED = "android.colorized";
    public static final String EXTRA_COMPACT_ACTIONS = "android.compactActions";
    public static final String EXTRA_COMPAT_TEMPLATE = "androidx.core.app.extra.COMPAT_TEMPLATE";
    public static final String EXTRA_CONVERSATION_TITLE = "android.conversationTitle";
    public static final String EXTRA_DECLINE_COLOR = "android.declineColor";
    public static final String EXTRA_DECLINE_INTENT = "android.declineIntent";
    public static final String EXTRA_HANG_UP_INTENT = "android.hangUpIntent";
    public static final String EXTRA_HIDDEN_CONVERSATION_TITLE = "android.hiddenConversationTitle";
    public static final String EXTRA_HISTORIC_MESSAGES = "android.messages.historic";
    public static final String EXTRA_INFO_TEXT = "android.infoText";
    public static final String EXTRA_IS_GROUP_CONVERSATION = "android.isGroupConversation";
    public static final String EXTRA_LARGE_ICON = "android.largeIcon";
    public static final String EXTRA_LARGE_ICON_BIG = "android.largeIcon.big";
    public static final String EXTRA_MEDIA_SESSION = "android.mediaSession";
    public static final String EXTRA_MESSAGES = "android.messages";
    public static final String EXTRA_MESSAGING_STYLE_USER = "android.messagingStyleUser";
    public static final String EXTRA_NOTIFICATION_ID = "android.intent.extra.NOTIFICATION_ID";
    public static final String EXTRA_NOTIFICATION_TAG = "android.intent.extra.NOTIFICATION_TAG";

    @Deprecated
    public static final String EXTRA_PEOPLE = "android.people";
    public static final String EXTRA_PEOPLE_LIST = "android.people.list";
    public static final String EXTRA_PICTURE = "android.picture";
    public static final String EXTRA_PICTURE_CONTENT_DESCRIPTION = "android.pictureContentDescription";
    public static final String EXTRA_PICTURE_ICON = "android.pictureIcon";
    public static final String EXTRA_PREFER_SMALL_ICON = "android.app.preferSmallIcon";
    public static final String EXTRA_PROGRESS = "android.progress";
    public static final String EXTRA_PROGRESS_END_ICON = "android.progressEndIcon";
    public static final String EXTRA_PROGRESS_INDETERMINATE = "android.progressIndeterminate";
    public static final String EXTRA_PROGRESS_MAX = "android.progressMax";
    public static final String EXTRA_PROGRESS_POINTS = "android.progressPoints";
    public static final String EXTRA_PROGRESS_SEGMENTS = "android.progressSegments";
    public static final String EXTRA_PROGRESS_START_ICON = "android.progressStartIcon";
    public static final String EXTRA_PROGRESS_TRACKER_ICON = "android.progressTrackerIcon";
    public static final String EXTRA_REMOTE_INPUT_HISTORY = "android.remoteInputHistory";
    public static final String EXTRA_REQUEST_PROMOTED_ONGOING = "android.requestPromotedOngoing";
    public static final String EXTRA_SELF_DISPLAY_NAME = "android.selfDisplayName";
    public static final String EXTRA_SHORT_CRITICAL_TEXT = "android.shortCriticalText";
    public static final String EXTRA_SHOW_BIG_PICTURE_WHEN_COLLAPSED = "android.showBigPictureWhenCollapsed";
    public static final String EXTRA_SHOW_CHRONOMETER = "android.showChronometer";
    public static final String EXTRA_SHOW_WHEN = "android.showWhen";
    public static final String EXTRA_SMALL_ICON = "android.icon";
    public static final String EXTRA_STYLED_BY_PROGRESS = "android.styledByProgress";
    public static final String EXTRA_SUB_TEXT = "android.subText";
    public static final String EXTRA_SUMMARY_TEXT = "android.summaryText";
    public static final String EXTRA_TEMPLATE = "android.template";
    public static final String EXTRA_TEXT = "android.text";
    public static final String EXTRA_TEXT_LINES = "android.textLines";
    public static final String EXTRA_TITLE = "android.title";
    public static final String EXTRA_TITLE_BIG = "android.title.big";
    public static final String EXTRA_VERIFICATION_ICON = "android.verificationIcon";
    public static final String EXTRA_VERIFICATION_ICON_COMPAT = "android.verificationIconCompat";
    public static final String EXTRA_VERIFICATION_TEXT = "android.verificationText";
    public static final int FLAG_AUTO_CANCEL = 16;
    public static final int FLAG_BUBBLE = 4096;
    public static final int FLAG_FOREGROUND_SERVICE = 64;
    public static final int FLAG_GROUP_SUMMARY = 512;

    @Deprecated
    public static final int FLAG_HIGH_PRIORITY = 128;
    public static final int FLAG_INSISTENT = 4;
    public static final int FLAG_LOCAL_ONLY = 256;
    public static final int FLAG_NO_CLEAR = 32;
    public static final int FLAG_ONGOING_EVENT = 2;
    public static final int FLAG_ONLY_ALERT_ONCE = 8;
    public static final int FLAG_SHOW_LIGHTS = 1;
    public static final int FOREGROUND_SERVICE_DEFAULT = 0;
    public static final int FOREGROUND_SERVICE_DEFERRED = 2;
    public static final int FOREGROUND_SERVICE_IMMEDIATE = 1;
    public static final int GROUP_ALERT_ALL = 0;
    public static final int GROUP_ALERT_CHILDREN = 2;
    public static final int GROUP_ALERT_SUMMARY = 1;
    public static final String GROUP_KEY_SILENT = "silent";
    public static final String INTENT_CATEGORY_NOTIFICATION_PREFERENCES = "android.intent.category.NOTIFICATION_PREFERENCES";
    public static final int MAX_ACTION_BUTTONS = 3;
    public static final int PRIORITY_DEFAULT = 0;
    public static final int PRIORITY_HIGH = 1;
    public static final int PRIORITY_LOW = -1;
    public static final int PRIORITY_MAX = 2;
    public static final int PRIORITY_MIN = -2;
    public static final int SEMANTIC_STYLE_CAUTION = 3;
    public static final int SEMANTIC_STYLE_DANGER = 4;
    public static final int SEMANTIC_STYLE_INFO = 1;
    public static final int SEMANTIC_STYLE_SAFE = 2;
    public static final int SEMANTIC_STYLE_UNSPECIFIED = 0;
    public static final int STREAM_DEFAULT = -1;
    public static final int VISIBILITY_PRIVATE = 0;
    public static final int VISIBILITY_PUBLIC = 1;
    public static final int VISIBILITY_SECRET = -1;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class BubbleMetadata {
        public PendingIntent a;
        public PendingIntent b;
        public IconCompat c;
        public int d;
        public int e;
        public int f;
        public String g;

        public static BubbleMetadata fromPlatform(Notification.BubbleMetadata bubbleMetadata) {
            if (bubbleMetadata == null) {
                return null;
            }
            int i = Build.VERSION.SDK_INT;
            if (i >= 30) {
                return k.a(bubbleMetadata);
            }
            if (i == 29) {
                return j.a(bubbleMetadata);
            }
            return null;
        }

        public static Notification.BubbleMetadata toPlatform(BubbleMetadata bubbleMetadata) {
            if (bubbleMetadata == null) {
                return null;
            }
            int i = Build.VERSION.SDK_INT;
            if (i >= 30) {
                return k.b(bubbleMetadata);
            }
            if (i == 29) {
                return j.b(bubbleMetadata);
            }
            return null;
        }

        public boolean getAutoExpandBubble() {
            return (this.f & 1) != 0;
        }

        public PendingIntent getDeleteIntent() {
            return this.b;
        }

        public int getDesiredHeight() {
            return this.d;
        }

        public int getDesiredHeightResId() {
            return this.e;
        }

        public IconCompat getIcon() {
            return this.c;
        }

        public PendingIntent getIntent() {
            return this.a;
        }

        public String getShortcutId() {
            return this.g;
        }

        public boolean isNotificationSuppressed() {
            return (this.f & 2) != 0;
        }

        public void setFlags(int i) {
            this.f = i;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Extender {
        Builder extend(Builder builder);
    }

    @Deprecated
    public NotificationCompat() {
    }

    public static ParcelableSpan createSemanticStyleAnnotation(int i) {
        return new Annotation("android.app.notification.semanticStyle", String.valueOf(i));
    }

    public static Action getAction(Notification notification, int i) {
        RemoteInput[] remoteInputArr;
        int iA;
        int iB;
        int i2;
        Notification.Action action = notification.actions[i];
        android.app.RemoteInput[] remoteInputs = action.getRemoteInputs();
        if (remoteInputs == null) {
            remoteInputArr = null;
        } else {
            RemoteInput[] remoteInputArr2 = new RemoteInput[remoteInputs.length];
            for (int i3 = 0; i3 < remoteInputs.length; i3++) {
                android.app.RemoteInput remoteInput = remoteInputs[i3];
                remoteInputArr2[i3] = new RemoteInput(remoteInput.getResultKey(), remoteInput.getLabel(), remoteInput.getChoices(), remoteInput.getAllowFreeFormInput(), Build.VERSION.SDK_INT >= 29 ? ua.i(remoteInput) : 0, remoteInput.getExtras(), null);
            }
            remoteInputArr = remoteInputArr2;
        }
        int i4 = Build.VERSION.SDK_INT;
        boolean z = i4 >= 24 ? action.getExtras().getBoolean("android.support.allowGeneratedReplies") || d1.i(action) : action.getExtras().getBoolean("android.support.allowGeneratedReplies");
        boolean z2 = action.getExtras().getBoolean("android.support.action.showsUserInterface", true);
        int iT = i4 >= 28 ? l2.t(action) : action.getExtras().getInt("android.support.action.semanticAction", 0);
        boolean zN = i4 >= 29 ? ua.n(action) : false;
        if (i4 >= 37) {
            iA = f.a(action);
            iB = f.b(action);
        } else {
            iA = 0;
            iB = 0;
        }
        boolean zA = i4 >= 31 ? e.a(action) : false;
        if (action.getIcon() != null || (i2 = action.icon) == 0) {
            return new Action(action.getIcon() != null ? IconCompat.createFromIconOrNullIfZeroResId(action.getIcon()) : null, action.title, action.actionIntent, action.getExtras(), remoteInputArr, (RemoteInput[]) null, z, iT, z2, zN, iA, iB, zA);
        }
        return new Action(i2, action.title, action.actionIntent, action.getExtras(), remoteInputArr, (RemoteInput[]) null, z, iT, z2, zN, iA, iB, zA);
    }

    public static int getActionCount(Notification notification) {
        Notification.Action[] actionArr = notification.actions;
        if (actionArr != null) {
            return actionArr.length;
        }
        return 0;
    }

    public static boolean getAllowSystemGeneratedContextualActions(Notification notification) {
        if (Build.VERSION.SDK_INT >= 29) {
            return ua.f(notification);
        }
        return false;
    }

    public static boolean getAutoCancel(Notification notification) {
        return (notification.flags & 16) != 0;
    }

    public static int getBadgeIconType(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.p(notification);
        }
        return 0;
    }

    public static BubbleMetadata getBubbleMetadata(Notification notification) {
        if (Build.VERSION.SDK_INT >= 29) {
            return BubbleMetadata.fromPlatform(ua.g(notification));
        }
        return null;
    }

    public static String getCategory(Notification notification) {
        return notification.category;
    }

    public static String getChannelId(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.r(notification);
        }
        return null;
    }

    public static int getColor(Notification notification) {
        return notification.color;
    }

    public static CharSequence getContentInfo(Notification notification) {
        return notification.extras.getCharSequence(EXTRA_INFO_TEXT);
    }

    public static CharSequence getContentText(Notification notification) {
        return notification.extras.getCharSequence(EXTRA_TEXT);
    }

    public static CharSequence getContentTitle(Notification notification) {
        return notification.extras.getCharSequence(EXTRA_TITLE);
    }

    @ReplaceWith
    @Deprecated
    public static Bundle getExtras(Notification notification) {
        return notification.extras;
    }

    public static String getGroup(Notification notification) {
        return notification.getGroup();
    }

    public static int getGroupAlertBehavior(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.u(notification);
        }
        return 0;
    }

    public static List<Action> getInvisibleActions(Notification notification) {
        Bundle bundle;
        Bundle[] bundleArr;
        Bundle[] bundleArr2;
        ArrayList arrayList = new ArrayList();
        Bundle bundle2 = notification.extras.getBundle("android.car.EXTENSIONS");
        if (bundle2 != null && (bundle = bundle2.getBundle("invisible_actions")) != null) {
            for (int i = 0; i < bundle.size(); i++) {
                Bundle bundle3 = bundle.getBundle(Integer.toString(i));
                Bundle bundle4 = bundle3.getBundle("extras");
                boolean z = bundle4 != null ? bundle4.getBoolean("android.support.allowGeneratedReplies", false) : false;
                int i2 = bundle3.getInt("icon");
                CharSequence charSequence = bundle3.getCharSequence("title");
                PendingIntent pendingIntent = (PendingIntent) bundle3.getParcelable("actionIntent");
                Bundle bundle5 = bundle3.getBundle("extras");
                Parcelable[] parcelableArray = bundle3.getParcelableArray("remoteInputs");
                if ((parcelableArray instanceof Bundle[]) || parcelableArray == null) {
                    bundleArr = (Bundle[]) parcelableArray;
                } else {
                    bundleArr = (Bundle[]) Arrays.copyOf(parcelableArray, parcelableArray.length, Bundle[].class);
                    bundle3.putParcelableArray("remoteInputs", bundleArr);
                }
                RemoteInput[] remoteInputArrA = a0.a(bundleArr);
                Parcelable[] parcelableArray2 = bundle3.getParcelableArray("dataOnlyRemoteInputs");
                if ((parcelableArray2 instanceof Bundle[]) || parcelableArray2 == null) {
                    bundleArr2 = (Bundle[]) parcelableArray2;
                } else {
                    bundleArr2 = (Bundle[]) Arrays.copyOf(parcelableArray2, parcelableArray2.length, Bundle[].class);
                    bundle3.putParcelableArray("dataOnlyRemoteInputs", bundleArr2);
                }
                arrayList.add(new Action(i2, charSequence, pendingIntent, bundle5, remoteInputArrA, a0.a(bundleArr2), z, bundle3.getInt("semanticAction"), bundle3.getBoolean("showsUserInterface"), false, 0, 0, false));
            }
        }
        return arrayList;
    }

    public static boolean getLocalOnly(Notification notification) {
        return (notification.flags & 256) != 0;
    }

    public static LocusIdCompat getLocusId(Notification notification) {
        LocusId locusIdL;
        if (Build.VERSION.SDK_INT < 29 || (locusIdL = ua.l(notification)) == null) {
            return null;
        }
        return LocusIdCompat.toLocusIdCompat(locusIdL);
    }

    public static boolean getOngoing(Notification notification) {
        return (notification.flags & 2) != 0;
    }

    public static boolean getOnlyAlertOnce(Notification notification) {
        return (notification.flags & 8) != 0;
    }

    public static List<Person> getPeople(Notification notification) {
        ArrayList arrayList = new ArrayList();
        int i = 0;
        if (Build.VERSION.SDK_INT >= 28) {
            ArrayList parcelableArrayList = notification.extras.getParcelableArrayList(EXTRA_PEOPLE_LIST);
            if (parcelableArrayList != null && !parcelableArrayList.isEmpty()) {
                int size = parcelableArrayList.size();
                while (i < size) {
                    Object obj = parcelableArrayList.get(i);
                    i++;
                    arrayList.add(Person.fromAndroidPerson(dx.e(obj)));
                }
            }
        } else {
            String[] stringArray = notification.extras.getStringArray(EXTRA_PEOPLE);
            if (stringArray != null && stringArray.length != 0) {
                int length = stringArray.length;
                while (i < length) {
                    arrayList.add(new Person.Builder().setUri(stringArray[i]).build());
                    i++;
                }
            }
        }
        return arrayList;
    }

    public static Notification getPublicVersion(Notification notification) {
        return notification.publicVersion;
    }

    public static CharSequence getSettingsText(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.A(notification);
        }
        return null;
    }

    public static String getShortCriticalText(Notification notification) {
        return notification.extras.getString(EXTRA_SHORT_CRITICAL_TEXT);
    }

    public static String getShortcutId(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.B(notification);
        }
        return null;
    }

    public static boolean getShowWhen(Notification notification) {
        return notification.extras.getBoolean(EXTRA_SHOW_WHEN);
    }

    public static String getSortKey(Notification notification) {
        return notification.getSortKey();
    }

    public static CharSequence getSubText(Notification notification) {
        return notification.extras.getCharSequence(EXTRA_SUB_TEXT);
    }

    public static long getTimeoutAfter(Notification notification) {
        if (Build.VERSION.SDK_INT >= 26) {
            return e1.D(notification);
        }
        return 0L;
    }

    public static boolean getUsesChronometer(Notification notification) {
        return notification.extras.getBoolean(EXTRA_SHOW_CHRONOMETER);
    }

    public static int getVisibility(Notification notification) {
        return notification.visibility;
    }

    public static boolean hasPromotableCharacteristics(Notification notification) {
        if (Build.VERSION.SDK_INT >= 36) {
            return z0.f(notification);
        }
        return false;
    }

    public static boolean isGroupSummary(Notification notification) {
        return (notification.flags & 512) != 0;
    }

    public static boolean isRequestPromotedOngoing(Notification notification) {
        return notification.extras.getBoolean(EXTRA_REQUEST_PROMOTED_ONGOING, false);
    }

    public static Bitmap reduceLargeIconSize(Context context, Bitmap bitmap) {
        if (bitmap == null || Build.VERSION.SDK_INT >= 27) {
            return bitmap;
        }
        Resources resources = context.getResources();
        int dimensionPixelSize = resources.getDimensionPixelSize(xf1.compat_notification_large_icon_max_width);
        int dimensionPixelSize2 = resources.getDimensionPixelSize(xf1.compat_notification_large_icon_max_height);
        if (bitmap.getWidth() <= dimensionPixelSize && bitmap.getHeight() <= dimensionPixelSize2) {
            return bitmap;
        }
        double dMin = Math.min(((double) dimensionPixelSize) / ((double) Math.max(1, bitmap.getWidth())), ((double) dimensionPixelSize2) / ((double) Math.max(1, bitmap.getHeight())));
        return Bitmap.createScaledBitmap(bitmap, (int) Math.ceil(((double) bitmap.getWidth()) * dMin), (int) Math.ceil(((double) bitmap.getHeight()) * dMin), true);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public boolean A;
        public String B;
        public Bundle C;
        public int D;
        public int E;
        public Notification F;
        public RemoteViews G;
        public RemoteViews H;
        public RemoteViews I;
        public String J;
        public int K;
        public String L;
        public LocusIdCompat M;
        public long N;
        public int O;
        public int P;
        public boolean Q;
        public BubbleMetadata R;
        public final Notification S;
        public boolean T;
        public Icon U;
        public final ArrayList a;
        public CharSequence b;
        public CharSequence c;
        public String d;
        public PendingIntent e;
        public PendingIntent f;
        public RemoteViews g;
        public IconCompat h;
        public CharSequence i;
        public int j;
        public int k;
        public boolean l;
        public boolean m;
        public ArrayList<Action> mActions;
        public Context mContext;

        @Deprecated
        public ArrayList<String> mPeople;
        public ArrayList<Person> mPersonList;
        public boolean n;
        public Style o;
        public CharSequence p;
        public CharSequence q;
        public CharSequence[] r;
        public int s;
        public int t;
        public boolean u;
        public String v;
        public boolean w;
        public String x;
        public boolean y;
        public boolean z;

        /* JADX WARN: Code duplicated, block: B:16:0x00fc  */
        public Builder(Context context, Notification notification) {
            Bundle bundle;
            ArrayList parcelableArrayList;
            g gVar;
            Set setI;
            this(context, NotificationCompat.getChannelId(notification));
            Bundle bundle2 = notification.extras;
            Style styleExtractStyleFromNotification = Style.extractStyleFromNotification(notification);
            boolean z = true;
            Builder sound = setContentTitle(NotificationCompat.getContentTitle(notification)).setContentText(NotificationCompat.getContentText(notification)).setContentInfo(NotificationCompat.getContentInfo(notification)).setSubText(NotificationCompat.getSubText(notification)).setSettingsText(NotificationCompat.getSettingsText(notification)).setStyle(styleExtractStyleFromNotification).setGroup(NotificationCompat.getGroup(notification)).setGroupSummary(NotificationCompat.isGroupSummary(notification)).setLocusId(NotificationCompat.getLocusId(notification)).setWhen(notification.when).setShowWhen(NotificationCompat.getShowWhen(notification)).setUsesChronometer(NotificationCompat.getUsesChronometer(notification)).setAutoCancel(NotificationCompat.getAutoCancel(notification)).setOnlyAlertOnce(NotificationCompat.getOnlyAlertOnce(notification)).setOngoing(NotificationCompat.getOngoing(notification)).setLocalOnly(NotificationCompat.getLocalOnly(notification)).setLargeIcon(notification.largeIcon).setBadgeIconType(NotificationCompat.getBadgeIconType(notification)).setCategory(NotificationCompat.getCategory(notification)).setBubbleMetadata(NotificationCompat.getBubbleMetadata(notification)).setNumber(notification.number).setTicker(notification.tickerText).setContentIntent(notification.contentIntent).setDeleteIntent(notification.deleteIntent).setFullScreenIntent(notification.fullScreenIntent, (notification.flags & 128) != 0).setSound(notification.sound, notification.audioStreamType);
            int i = Build.VERSION.SDK_INT;
            if (i < 26) {
                int i2 = notification.defaults;
                if ((i2 & 1) != 0 || (2 & i2) != 0 || notification.vibrate != null || notification.sound != null) {
                    z = false;
                }
            } else if (!NotificationCompat.GROUP_KEY_SILENT.equals(notification.getGroup()) && (!NotificationCompat.isGroupSummary(notification) ? NotificationCompat.getGroupAlertBehavior(notification) != 1 : NotificationCompat.getGroupAlertBehavior(notification) != 2)) {
                z = false;
            }
            Builder smallIcon = sound.setSilent(z).setVibrate(notification.vibrate).setLights(notification.ledARGB, notification.ledOnMS, notification.ledOffMS).setDefaults(notification.defaults).setPriority(notification.priority).setColor(NotificationCompat.getColor(notification)).setVisibility(NotificationCompat.getVisibility(notification)).setPublicVersion(NotificationCompat.getPublicVersion(notification)).setSortKey(NotificationCompat.getSortKey(notification)).setTimeoutAfter(NotificationCompat.getTimeoutAfter(notification)).setShortcutId(NotificationCompat.getShortcutId(notification)).setProgress(bundle2.getInt(NotificationCompat.EXTRA_PROGRESS_MAX), bundle2.getInt(NotificationCompat.EXTRA_PROGRESS), bundle2.getBoolean(NotificationCompat.EXTRA_PROGRESS_INDETERMINATE)).setAllowSystemGeneratedContextualActions(NotificationCompat.getAllowSystemGeneratedContextualActions(notification)).setSmallIcon(notification.icon, notification.iconLevel);
            if (notification.extras == null) {
                bundle = null;
            } else {
                bundle = new Bundle(notification.extras);
                bundle.remove(NotificationCompat.EXTRA_TITLE);
                bundle.remove(NotificationCompat.EXTRA_TEXT);
                bundle.remove(NotificationCompat.EXTRA_INFO_TEXT);
                bundle.remove(NotificationCompat.EXTRA_SUB_TEXT);
                if (i >= 36) {
                    bundle.remove(NotificationCompat.EXTRA_SHORT_CRITICAL_TEXT);
                }
                bundle.remove(NotificationCompat.EXTRA_CHANNEL_ID);
                bundle.remove(NotificationCompat.EXTRA_CHANNEL_GROUP_ID);
                bundle.remove(NotificationCompat.EXTRA_SHOW_WHEN);
                bundle.remove(NotificationCompat.EXTRA_PROGRESS);
                bundle.remove(NotificationCompat.EXTRA_PROGRESS_MAX);
                bundle.remove(NotificationCompat.EXTRA_PROGRESS_INDETERMINATE);
                bundle.remove(NotificationCompat.EXTRA_CHRONOMETER_COUNT_DOWN);
                bundle.remove(NotificationCompat.EXTRA_COLORIZED);
                bundle.remove(NotificationCompat.EXTRA_PEOPLE_LIST);
                bundle.remove(NotificationCompat.EXTRA_PEOPLE);
                bundle.remove("android.support.sortKey");
                bundle.remove("android.support.groupKey");
                bundle.remove("android.support.isGroupSummary");
                bundle.remove("android.support.localOnly");
                bundle.remove("android.support.actionExtras");
                Bundle bundle3 = bundle.getBundle("android.car.EXTENSIONS");
                if (bundle3 != null) {
                    Bundle bundle4 = new Bundle(bundle3);
                    bundle4.remove("invisible_actions");
                    bundle.putBundle("android.car.EXTENSIONS", bundle4);
                }
                if (styleExtractStyleFromNotification != null) {
                    styleExtractStyleFromNotification.clearCompatExtraKeys(bundle);
                }
            }
            smallIcon.addExtras(bundle);
            this.U = notification.getSmallIcon();
            Icon largeIcon = notification.getLargeIcon();
            if (largeIcon != null) {
                this.h = IconCompat.createFromIcon(largeIcon);
            }
            Notification.Action[] actionArr = notification.actions;
            if (actionArr != null && actionArr.length != 0) {
                int length = actionArr.length;
                int i3 = 0;
                while (i3 < length) {
                    Notification.Action action = actionArr[i3];
                    if (action.getIcon() != null) {
                        gVar = new g(IconCompat.createFromIconOrNullIfZeroResId(action.getIcon()), action.title, action.actionIntent);
                        length = length;
                    } else {
                        int i4 = action.icon;
                        gVar = new g(i4 == 0 ? null : IconCompat.createWithResource(null, "", i4), action.title, action.actionIntent, new Bundle());
                    }
                    android.app.RemoteInput[] remoteInputs = action.getRemoteInputs();
                    if (remoteInputs != null && remoteInputs.length != 0) {
                        int length2 = remoteInputs.length;
                        int i5 = 0;
                        while (i5 < length2) {
                            android.app.RemoteInput remoteInput = remoteInputs[i5];
                            String resultKey = remoteInput.getResultKey();
                            HashSet hashSet = new HashSet();
                            android.app.RemoteInput[] remoteInputArr = remoteInputs;
                            Bundle bundle5 = new Bundle();
                            if (resultKey == null) {
                                jj1.h("Result key can't be null");
                                throw null;
                            }
                            CharSequence label = remoteInput.getLabel();
                            CharSequence[] choices = remoteInput.getChoices();
                            boolean allowFreeFormInput = remoteInput.getAllowFreeFormInput();
                            int i6 = length2;
                            Bundle extras = remoteInput.getExtras();
                            if (extras != null) {
                                bundle5.putAll(extras);
                            }
                            if (Build.VERSION.SDK_INT >= 26 && (setI = e1.i(remoteInput)) != null) {
                                Iterator it = setI.iterator();
                                while (it.hasNext()) {
                                    hashSet.add((String) it.next());
                                }
                            }
                            RemoteInput remoteInput2 = new RemoteInput(resultKey, label, choices, allowFreeFormInput, Build.VERSION.SDK_INT >= 29 ? ua.j(remoteInput) : 0, bundle5, hashSet);
                            ArrayList arrayList = gVar.f;
                            if (arrayList == null) {
                                arrayList = new ArrayList();
                                gVar.f = arrayList;
                            }
                            arrayList.add(remoteInput2);
                            i5++;
                            remoteInputs = remoteInputArr;
                            length2 = i6;
                        }
                    }
                    int i7 = Build.VERSION.SDK_INT;
                    if (i7 >= 24) {
                        gVar.d = b.a(action);
                    }
                    if (i7 >= 28) {
                        gVar.g = c.a(action);
                    }
                    if (i7 >= 29) {
                        gVar.i = d.a(action);
                    }
                    if (i7 >= 31) {
                        gVar.l = e.a(action);
                    }
                    if (i7 >= 37) {
                        gVar.k = f.b(action);
                        gVar.j = f.a(action);
                    }
                    Bundle extras2 = action.getExtras();
                    if (extras2 != null) {
                        gVar.e.putAll(extras2);
                    }
                    addAction(gVar.a());
                    i3++;
                    actionArr = actionArr;
                    length = length;
                }
            }
            List<Action> invisibleActions = NotificationCompat.getInvisibleActions(notification);
            if (!invisibleActions.isEmpty()) {
                Iterator<Action> it2 = invisibleActions.iterator();
                while (it2.hasNext()) {
                    addInvisibleAction(it2.next());
                }
            }
            String[] stringArray = notification.extras.getStringArray(NotificationCompat.EXTRA_PEOPLE);
            if (stringArray != null && stringArray.length != 0) {
                for (String str : stringArray) {
                    addPerson(str);
                }
            }
            if (Build.VERSION.SDK_INT >= 28 && (parcelableArrayList = notification.extras.getParcelableArrayList(NotificationCompat.EXTRA_PEOPLE_LIST)) != null && !parcelableArrayList.isEmpty()) {
                int size = parcelableArrayList.size();
                int i8 = 0;
                while (i8 < size) {
                    Object obj = parcelableArrayList.get(i8);
                    i8++;
                    addPerson(Person.fromAndroidPerson(dx.e(obj)));
                }
            }
            int i9 = Build.VERSION.SDK_INT;
            if (i9 >= 24 && bundle2.containsKey(NotificationCompat.EXTRA_CHRONOMETER_COUNT_DOWN)) {
                setChronometerCountDown(bundle2.getBoolean(NotificationCompat.EXTRA_CHRONOMETER_COUNT_DOWN));
            }
            if (i9 >= 26 && bundle2.containsKey(NotificationCompat.EXTRA_COLORIZED)) {
                setColorized(bundle2.getBoolean(NotificationCompat.EXTRA_COLORIZED));
            }
            if (i9 < 36 || !bundle2.containsKey(NotificationCompat.EXTRA_SHORT_CRITICAL_TEXT)) {
                return;
            }
            setShortCriticalText(bundle2.getString(NotificationCompat.EXTRA_SHORT_CRITICAL_TEXT));
        }

        public static String a(CharSequence charSequence) {
            if (charSequence == null) {
                return null;
            }
            String string = charSequence.toString();
            return (string != null && string.length() > 5120) ? string.substring(0, 5120) : string;
        }

        public static CharSequence limitCharSequenceLength(CharSequence charSequence) {
            return (charSequence != null && charSequence.length() > 5120) ? charSequence.subSequence(0, 5120) : charSequence;
        }

        public Builder addAction(int i, CharSequence charSequence, PendingIntent pendingIntent) {
            this.mActions.add(new Action(i, charSequence, pendingIntent));
            return this;
        }

        public Builder addExtras(Bundle bundle) {
            if (bundle != null) {
                Bundle bundle2 = this.C;
                if (bundle2 == null) {
                    this.C = new Bundle(bundle);
                    return this;
                }
                bundle2.putAll(bundle);
            }
            return this;
        }

        public Builder addInvisibleAction(int i, CharSequence charSequence, PendingIntent pendingIntent) {
            this.a.add(new Action(i, charSequence, pendingIntent));
            return this;
        }

        @Deprecated
        public Builder addPerson(String str) {
            if (str != null && !str.isEmpty()) {
                this.mPeople.add(str);
            }
            return this;
        }

        public final void b(int i, boolean z) {
            Notification notification = this.S;
            if (z) {
                notification.flags = i | notification.flags;
            } else {
                notification.flags = (~i) & notification.flags;
            }
        }

        public Notification build() {
            return new z(this).b();
        }

        public Builder clearActions() {
            this.mActions.clear();
            return this;
        }

        public Builder clearInvisibleActions() {
            this.a.clear();
            Bundle bundle = this.C.getBundle("android.car.EXTENSIONS");
            if (bundle != null) {
                Bundle bundle2 = new Bundle(bundle);
                bundle2.remove("invisible_actions");
                this.C.putBundle("android.car.EXTENSIONS", bundle2);
            }
            return this;
        }

        public Builder clearPeople() {
            this.mPersonList.clear();
            this.mPeople.clear();
            return this;
        }

        public RemoteViews createBigContentView() {
            RemoteViews remoteViewsMakeBigContentView;
            Style style;
            if (this.H != null && ((style = this.o) == null || !style.displayCustomViewInline())) {
                return this.H;
            }
            z zVar = new z(this);
            Style style2 = this.o;
            if (style2 != null && (remoteViewsMakeBigContentView = style2.makeBigContentView(zVar)) != null) {
                return remoteViewsMakeBigContentView;
            }
            Notification notificationB = zVar.b();
            return Build.VERSION.SDK_INT >= 24 ? m.a(m.d(this.mContext, notificationB)) : notificationB.bigContentView;
        }

        public RemoteViews createContentView() {
            RemoteViews remoteViewsMakeContentView;
            Style style;
            if (this.G != null && ((style = this.o) == null || !style.displayCustomViewInline())) {
                return this.G;
            }
            z zVar = new z(this);
            Style style2 = this.o;
            if (style2 != null && (remoteViewsMakeContentView = style2.makeContentView(zVar)) != null) {
                return remoteViewsMakeContentView;
            }
            Notification notificationB = zVar.b();
            return Build.VERSION.SDK_INT >= 24 ? m.b(m.d(this.mContext, notificationB)) : notificationB.contentView;
        }

        public RemoteViews createHeadsUpContentView() {
            RemoteViews remoteViewsMakeHeadsUpContentView;
            Style style;
            if (this.I != null && ((style = this.o) == null || !style.displayCustomViewInline())) {
                return this.I;
            }
            z zVar = new z(this);
            Style style2 = this.o;
            if (style2 != null && (remoteViewsMakeHeadsUpContentView = style2.makeHeadsUpContentView(zVar)) != null) {
                return remoteViewsMakeHeadsUpContentView;
            }
            Notification notificationB = zVar.b();
            return Build.VERSION.SDK_INT >= 24 ? m.c(m.d(this.mContext, notificationB)) : notificationB.headsUpContentView;
        }

        public Builder extend(Extender extender) {
            extender.extend(this);
            return this;
        }

        public RemoteViews getBigContentView() {
            return this.H;
        }

        public BubbleMetadata getBubbleMetadata() {
            return this.R;
        }

        public int getColor() {
            return this.D;
        }

        public RemoteViews getContentView() {
            return this.G;
        }

        public Bundle getExtras() {
            Bundle bundle = this.C;
            if (bundle != null) {
                return bundle;
            }
            Bundle bundle2 = new Bundle();
            this.C = bundle2;
            return bundle2;
        }

        public int getForegroundServiceBehavior() {
            return this.P;
        }

        public RemoteViews getHeadsUpContentView() {
            return this.I;
        }

        @Deprecated
        public Notification getNotification() {
            return build();
        }

        public int getPriority() {
            return this.k;
        }

        public long getWhenIfShowing() {
            if (this.l) {
                return this.S.when;
            }
            return 0L;
        }

        public Builder setAllowSystemGeneratedContextualActions(boolean z) {
            this.Q = z;
            return this;
        }

        public Builder setAutoCancel(boolean z) {
            b(16, z);
            return this;
        }

        public Builder setBadgeIconType(int i) {
            this.K = i;
            return this;
        }

        public Builder setBubbleMetadata(BubbleMetadata bubbleMetadata) {
            this.R = bubbleMetadata;
            return this;
        }

        public Builder setCategory(String str) {
            this.B = str;
            return this;
        }

        public Builder setChannelId(String str) {
            this.J = str;
            return this;
        }

        public Builder setChronometerCountDown(boolean z) {
            this.n = z;
            getExtras().putBoolean(NotificationCompat.EXTRA_CHRONOMETER_COUNT_DOWN, z);
            return this;
        }

        public Builder setColor(int i) {
            this.D = i;
            return this;
        }

        public Builder setColorized(boolean z) {
            this.z = z;
            this.A = true;
            return this;
        }

        public Builder setContent(RemoteViews remoteViews) {
            this.S.contentView = remoteViews;
            return this;
        }

        public Builder setContentInfo(CharSequence charSequence) {
            this.i = limitCharSequenceLength(charSequence);
            return this;
        }

        public Builder setContentIntent(PendingIntent pendingIntent) {
            this.e = pendingIntent;
            return this;
        }

        public Builder setContentText(CharSequence charSequence) {
            this.c = limitCharSequenceLength(charSequence);
            return this;
        }

        public Builder setContentTitle(CharSequence charSequence) {
            this.b = limitCharSequenceLength(charSequence);
            return this;
        }

        public Builder setCustomBigContentView(RemoteViews remoteViews) {
            this.H = remoteViews;
            return this;
        }

        public Builder setCustomContentView(RemoteViews remoteViews) {
            this.G = remoteViews;
            return this;
        }

        public Builder setCustomHeadsUpContentView(RemoteViews remoteViews) {
            this.I = remoteViews;
            return this;
        }

        public Builder setDefaults(int i) {
            Notification notification = this.S;
            notification.defaults = i;
            if ((i & 4) != 0) {
                notification.flags |= 1;
            }
            return this;
        }

        public Builder setDeleteIntent(PendingIntent pendingIntent) {
            this.S.deleteIntent = pendingIntent;
            return this;
        }

        public Builder setExtras(Bundle bundle) {
            this.C = bundle;
            return this;
        }

        public Builder setForegroundServiceBehavior(int i) {
            this.P = i;
            return this;
        }

        public Builder setFullScreenIntent(PendingIntent pendingIntent, boolean z) {
            this.f = pendingIntent;
            b(128, z);
            return this;
        }

        public Builder setGroup(String str) {
            this.v = str;
            return this;
        }

        public Builder setGroupAlertBehavior(int i) {
            this.O = i;
            return this;
        }

        public Builder setGroupSummary(boolean z) {
            this.w = z;
            return this;
        }

        public Builder setLargeIcon(Bitmap bitmap) {
            this.h = bitmap == null ? null : IconCompat.createWithBitmap(NotificationCompat.reduceLargeIconSize(this.mContext, bitmap));
            return this;
        }

        public Builder setLights(int i, int i2, int i3) {
            Notification notification = this.S;
            notification.ledARGB = i;
            notification.ledOnMS = i2;
            notification.ledOffMS = i3;
            notification.flags = ((i2 == 0 || i3 == 0) ? 0 : 1) | (notification.flags & (-2));
            return this;
        }

        public Builder setLocalOnly(boolean z) {
            this.y = z;
            return this;
        }

        public Builder setLocusId(LocusIdCompat locusIdCompat) {
            this.M = locusIdCompat;
            return this;
        }

        @Deprecated
        public Builder setNotificationSilent() {
            this.T = true;
            return this;
        }

        public Builder setNumber(int i) {
            this.j = i;
            return this;
        }

        public Builder setOngoing(boolean z) {
            b(2, z);
            return this;
        }

        public Builder setOnlyAlertOnce(boolean z) {
            b(8, z);
            return this;
        }

        public Builder setPriority(int i) {
            this.k = i;
            return this;
        }

        public Builder setProgress(int i, int i2, boolean z) {
            this.s = i;
            this.t = i2;
            this.u = z;
            return this;
        }

        public Builder setPublicVersion(Notification notification) {
            this.F = notification;
            return this;
        }

        public Builder setRemoteInputHistory(CharSequence[] charSequenceArr) {
            this.r = charSequenceArr;
            return this;
        }

        public Builder setRequestPromotedOngoing(boolean z) {
            getExtras().putBoolean(NotificationCompat.EXTRA_REQUEST_PROMOTED_ONGOING, z);
            return this;
        }

        public Builder setSettingsText(CharSequence charSequence) {
            this.q = limitCharSequenceLength(charSequence);
            return this;
        }

        public Builder setShortCriticalText(String str) {
            this.d = str;
            if (Build.VERSION.SDK_INT < 36) {
                getExtras().putString(NotificationCompat.EXTRA_SHORT_CRITICAL_TEXT, str);
            }
            return this;
        }

        public Builder setShortcutId(String str) {
            this.L = str;
            return this;
        }

        public Builder setShortcutInfo(ShortcutInfoCompat shortcutInfoCompat) {
            if (shortcutInfoCompat != null) {
                this.L = shortcutInfoCompat.getId();
                if (this.M == null) {
                    if (shortcutInfoCompat.getLocusId() != null) {
                        this.M = shortcutInfoCompat.getLocusId();
                    } else if (shortcutInfoCompat.getId() != null) {
                        this.M = new LocusIdCompat(shortcutInfoCompat.getId());
                    }
                }
                if (this.b == null) {
                    setContentTitle(shortcutInfoCompat.getShortLabel());
                }
            }
            return this;
        }

        public Builder setShowWhen(boolean z) {
            this.l = z;
            return this;
        }

        public Builder setSilent(boolean z) {
            this.T = z;
            return this;
        }

        public Builder setSmallIcon(IconCompat iconCompat) {
            this.U = iconCompat.toIcon(this.mContext);
            return this;
        }

        public Builder setSortKey(String str) {
            this.x = str;
            return this;
        }

        public Builder setSound(Uri uri) {
            Notification notification = this.S;
            notification.sound = uri;
            notification.audioStreamType = -1;
            notification.audioAttributes = new AudioAttributes.Builder().setContentType(4).setUsage(5).build();
            return this;
        }

        public Builder setStyle(Style style) {
            if (this.o != style) {
                this.o = style;
                if (style != null) {
                    style.setBuilder(this);
                }
            }
            return this;
        }

        public Builder setSubText(CharSequence charSequence) {
            this.p = limitCharSequenceLength(charSequence);
            return this;
        }

        @Deprecated
        public Builder setTicker(CharSequence charSequence, RemoteViews remoteViews) {
            this.S.tickerText = limitCharSequenceLength(charSequence);
            this.g = remoteViews;
            return this;
        }

        public Builder setTimeoutAfter(long j) {
            this.N = j;
            return this;
        }

        public Builder setUsesChronometer(boolean z) {
            this.m = z;
            return this;
        }

        public Builder setVibrate(long[] jArr) {
            this.S.vibrate = jArr;
            return this;
        }

        public Builder setVisibility(int i) {
            this.E = i;
            return this;
        }

        public Builder setWhen(long j) {
            this.S.when = j;
            return this;
        }

        public Builder setSmallIcon(int i) {
            this.S.icon = i;
            return this;
        }

        public Builder setSmallIcon(int i, int i2) {
            Notification notification = this.S;
            notification.icon = i;
            notification.iconLevel = i2;
            return this;
        }

        public Builder addAction(Action action) {
            if (action != null) {
                this.mActions.add(action);
            }
            return this;
        }

        public Builder addInvisibleAction(Action action) {
            if (action != null) {
                this.a.add(action);
            }
            return this;
        }

        public Builder setTicker(CharSequence charSequence) {
            this.S.tickerText = limitCharSequenceLength(charSequence);
            return this;
        }

        public Builder addPerson(Person person) {
            if (person != null) {
                this.mPersonList.add(person);
            }
            return this;
        }

        public Builder setLargeIcon(Icon icon) {
            this.h = icon == null ? null : IconCompat.createFromIcon(icon);
            return this;
        }

        public Builder setSound(Uri uri, int i) {
            Notification notification = this.S;
            notification.sound = uri;
            notification.audioStreamType = i;
            notification.audioAttributes = new AudioAttributes.Builder().setContentType(4).setLegacyStreamType(i).build();
            return this;
        }

        public Builder(Context context, String str) {
            this.mActions = new ArrayList<>();
            this.mPersonList = new ArrayList<>();
            this.a = new ArrayList();
            this.l = true;
            this.y = false;
            this.D = 0;
            this.E = 0;
            this.K = 0;
            this.O = 0;
            this.P = 0;
            Notification notification = new Notification();
            this.S = notification;
            this.mContext = context;
            this.J = str;
            notification.when = System.currentTimeMillis();
            notification.audioStreamType = -1;
            this.k = 0;
            this.mPeople = new ArrayList<>();
            this.Q = true;
        }

        @Deprecated
        public Builder(Context context) {
            this(context, (String) null);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Style {
        public CharSequence a;
        public CharSequence b;
        public boolean c = false;
        protected Builder mBuilder;

        public static Style a(String str) {
            if (str == null) {
                return null;
            }
            if (str.equals(Notification.BigPictureStyle.class.getName())) {
                return new h();
            }
            if (str.equals(Notification.BigTextStyle.class.getName())) {
                return new i();
            }
            if (str.equals(Notification.InboxStyle.class.getName())) {
                return new p();
            }
            int i = Build.VERSION.SDK_INT;
            if (i >= 36 && str.equals(vd.e().getName())) {
                return new x();
            }
            if (i >= 24) {
                if (str.equals(mp0.h().getName())) {
                    return new r();
                }
                if (str.equals(mp0.C().getName())) {
                    return new o();
                }
            }
            if (i < 37 || !str.equals(Notification.MetricStyle.class.getName())) {
                return null;
            }
            return new w();
        }

        private Bitmap createColoredBitmap(IconCompat iconCompat, int i, int i2) {
            Drawable drawableLoadDrawable = iconCompat.loadDrawable(this.mBuilder.mContext);
            int intrinsicWidth = i2 == 0 ? drawableLoadDrawable.getIntrinsicWidth() : i2;
            if (i2 == 0) {
                i2 = drawableLoadDrawable.getIntrinsicHeight();
            }
            Bitmap bitmapCreateBitmap = Bitmap.createBitmap(intrinsicWidth, i2, Bitmap.Config.ARGB_8888);
            drawableLoadDrawable.setBounds(0, 0, intrinsicWidth, i2);
            if (i != 0) {
                drawableLoadDrawable.mutate().setColorFilter(new PorterDuffColorFilter(i, PorterDuff.Mode.SRC_IN));
            }
            drawableLoadDrawable.draw(new Canvas(bitmapCreateBitmap));
            return bitmapCreateBitmap;
        }

        /* JADX WARN: Code duplicated, block: B:52:0x00a6  */
        public static Style extractStyleFromNotification(Notification notification) {
            Style rVar;
            Bundle extras = NotificationCompat.getExtras(notification);
            if (extras != null) {
                String string = extras.getString(NotificationCompat.EXTRA_COMPAT_TEMPLATE);
                if (string != null) {
                    switch (string) {
                        case "androidx.core.app.NotificationCompat$ProgressStyle":
                            rVar = new x();
                            break;
                        case "androidx.core.app.NotificationCompat$DecoratedCustomViewStyle":
                            rVar = new o();
                            break;
                        case "androidx.core.app.NotificationCompat$BigPictureStyle":
                            rVar = new h();
                            break;
                        case "androidx.core.app.NotificationCompat$MetricStyle":
                            rVar = new w();
                            break;
                        case "androidx.core.app.NotificationCompat$CallStyle":
                            rVar = new n();
                            break;
                        case "androidx.core.app.NotificationCompat$InboxStyle":
                            rVar = new p();
                            break;
                        case "androidx.core.app.NotificationCompat$BigTextStyle":
                            rVar = new i();
                            break;
                        case "androidx.core.app.NotificationCompat$MessagingStyle":
                            rVar = new r();
                            break;
                        default:
                            rVar = null;
                            break;
                    }
                } else {
                    rVar = null;
                }
                if (rVar == null) {
                    if (extras.containsKey(NotificationCompat.EXTRA_SELF_DISPLAY_NAME) || extras.containsKey(NotificationCompat.EXTRA_MESSAGING_STYLE_USER)) {
                        rVar = new r();
                    } else if (extras.containsKey(NotificationCompat.EXTRA_PICTURE) || extras.containsKey(NotificationCompat.EXTRA_PICTURE_ICON)) {
                        rVar = new h();
                    } else if (extras.containsKey(NotificationCompat.EXTRA_BIG_TEXT)) {
                        rVar = new i();
                    } else if (extras.containsKey(NotificationCompat.EXTRA_TEXT_LINES)) {
                        rVar = new p();
                    } else if (extras.containsKey(NotificationCompat.EXTRA_CALL_TYPE)) {
                        rVar = new n();
                    } else if (extras.containsKey(NotificationCompat.EXTRA_PROGRESS_SEGMENTS) || extras.containsKey(NotificationCompat.EXTRA_PROGRESS_POINTS)) {
                        rVar = new x();
                    } else {
                        rVar = extras.containsKey("android.metrics") ? new w() : a(extras.getString(NotificationCompat.EXTRA_TEMPLATE));
                    }
                }
                if (rVar != null) {
                    try {
                        rVar.restoreFromCompatExtras(extras);
                        return rVar;
                    } catch (ClassCastException unused) {
                        return null;
                    }
                }
            }
            return null;
        }

        public void addCompatExtras(Bundle bundle) {
            if (this.c) {
                bundle.putCharSequence(NotificationCompat.EXTRA_SUMMARY_TEXT, this.b);
            }
            CharSequence charSequence = this.a;
            if (charSequence != null) {
                bundle.putCharSequence(NotificationCompat.EXTRA_TITLE_BIG, charSequence);
            }
            String className = getClassName();
            if (className != null) {
                bundle.putString(NotificationCompat.EXTRA_COMPAT_TEMPLATE, className);
            }
        }

        /* JADX WARN: Code duplicated, block: B:34:0x00fa  */
        /* JADX WARN: Code duplicated, block: B:36:0x0105  */
        /* JADX WARN: Code duplicated, block: B:38:0x010f  */
        /* JADX WARN: Code duplicated, block: B:40:0x0123  */
        /* JADX WARN: Code duplicated, block: B:43:0x0134  */
        /* JADX WARN: Code duplicated, block: B:45:0x013a  */
        /* JADX WARN: Code duplicated, block: B:50:0x0169  */
        /* JADX WARN: Code duplicated, block: B:51:0x017a  */
        /* JADX WARN: Code duplicated, block: B:54:0x017f  */
        /* JADX WARN: Code duplicated, block: B:55:0x0181  */
        /* JADX WARN: Code duplicated, block: B:59:0x018a  */
        public RemoteViews applyStandardTemplate(boolean z, int i, boolean z2) {
            boolean z3;
            boolean z4;
            int i2;
            CharSequence charSequence;
            int i3;
            int i4;
            boolean z5;
            int i5;
            CharSequence charSequence2;
            Resources resources = this.mBuilder.mContext.getResources();
            RemoteViews remoteViews = new RemoteViews(this.mBuilder.mContext.getPackageName(), i);
            Builder builder = this.mBuilder;
            if (builder.h != null) {
                int i6 = tg1.icon;
                remoteViews.setViewVisibility(i6, 0);
                remoteViews.setImageViewBitmap(i6, createColoredBitmap(this.mBuilder.h, 0));
                if (z && this.mBuilder.S.icon != 0) {
                    int dimensionPixelSize = resources.getDimensionPixelSize(xf1.notification_right_icon_size);
                    int dimensionPixelSize2 = dimensionPixelSize - (resources.getDimensionPixelSize(xf1.notification_small_icon_background_padding) * 2);
                    Builder builder2 = this.mBuilder;
                    Bitmap bitmapB = b(builder2.S.icon, dimensionPixelSize, dimensionPixelSize2, builder2.getColor());
                    int i7 = tg1.right_icon;
                    remoteViews.setImageViewBitmap(i7, bitmapB);
                    remoteViews.setViewVisibility(i7, 0);
                }
            } else if (z && builder.S.icon != 0) {
                int i8 = tg1.icon;
                remoteViews.setViewVisibility(i8, 0);
                int dimensionPixelSize3 = resources.getDimensionPixelSize(xf1.notification_large_icon_width) - resources.getDimensionPixelSize(xf1.notification_big_circle_margin);
                int dimensionPixelSize4 = resources.getDimensionPixelSize(xf1.notification_small_icon_size_as_large);
                Builder builder3 = this.mBuilder;
                remoteViews.setImageViewBitmap(i8, b(builder3.S.icon, dimensionPixelSize3, dimensionPixelSize4, builder3.getColor()));
            }
            CharSequence charSequence3 = this.mBuilder.b;
            if (charSequence3 != null) {
                remoteViews.setTextViewText(tg1.title, charSequence3);
            }
            CharSequence charSequence4 = this.mBuilder.c;
            boolean z6 = true;
            if (charSequence4 != null) {
                remoteViews.setTextViewText(tg1.text, charSequence4);
                z3 = true;
            } else {
                z3 = false;
            }
            Builder builder4 = this.mBuilder;
            CharSequence charSequence5 = builder4.i;
            if (charSequence5 == null) {
                if (builder4.j > 0) {
                    if (this.mBuilder.j > resources.getInteger(bh1.status_bar_notification_info_maxnum)) {
                        i2 = tg1.info;
                        remoteViews.setTextViewText(i2, resources.getString(lh1.status_bar_notification_info_overflow));
                    } else {
                        NumberFormat integerInstance = NumberFormat.getIntegerInstance();
                        int i9 = tg1.info;
                        remoteViews.setTextViewText(i9, integerInstance.format(this.mBuilder.j));
                        i2 = i9;
                    }
                    remoteViews.setViewVisibility(i2, 0);
                } else {
                    remoteViews.setViewVisibility(tg1.info, 8);
                    z4 = false;
                }
                charSequence = this.mBuilder.p;
                if (charSequence != null) {
                    i5 = tg1.text;
                    remoteViews.setTextViewText(i5, charSequence);
                    charSequence2 = this.mBuilder.c;
                    if (charSequence2 != null) {
                        int i10 = tg1.text2;
                        remoteViews.setTextViewText(i10, charSequence2);
                        remoteViews.setViewVisibility(i10, 0);
                        if (z2) {
                            remoteViews.setTextViewTextSize(i5, 0, resources.getDimensionPixelSize(xf1.notification_subtext_size));
                        }
                        remoteViews.setViewPadding(tg1.line1, 0, 0, 0, 0);
                    } else {
                        remoteViews.setViewVisibility(tg1.text2, 8);
                    }
                }
                if (this.mBuilder.getWhenIfShowing() != 0) {
                    z6 = z4;
                } else if (this.mBuilder.m) {
                    i4 = tg1.chronometer;
                    remoteViews.setViewVisibility(i4, 0);
                    remoteViews.setLong(i4, "setBase", (SystemClock.elapsedRealtime() - System.currentTimeMillis()) + this.mBuilder.getWhenIfShowing());
                    remoteViews.setBoolean(i4, "setStarted", true);
                    z5 = this.mBuilder.n;
                    if (z5 && Build.VERSION.SDK_INT >= 24) {
                        y.a(remoteViews, i4, z5);
                    }
                } else {
                    int i11 = tg1.time;
                    remoteViews.setViewVisibility(i11, 0);
                    remoteViews.setLong(i11, "setTime", this.mBuilder.getWhenIfShowing());
                }
                int i12 = tg1.right_side;
                if (z6) {
                    i3 = 0;
                } else {
                    i3 = 8;
                }
                remoteViews.setViewVisibility(i12, i3);
                remoteViews.setViewVisibility(tg1.line3, z3 ? 0 : 8);
                return remoteViews;
            }
            int i13 = tg1.info;
            remoteViews.setTextViewText(i13, charSequence5);
            remoteViews.setViewVisibility(i13, 0);
            z3 = true;
            z4 = true;
            charSequence = this.mBuilder.p;
            if (charSequence != null) {
                i5 = tg1.text;
                remoteViews.setTextViewText(i5, charSequence);
                charSequence2 = this.mBuilder.c;
                if (charSequence2 != null) {
                    int i14 = tg1.text2;
                    remoteViews.setTextViewText(i14, charSequence2);
                    remoteViews.setViewVisibility(i14, 0);
                    if (z2) {
                        remoteViews.setTextViewTextSize(i5, 0, resources.getDimensionPixelSize(xf1.notification_subtext_size));
                    }
                    remoteViews.setViewPadding(tg1.line1, 0, 0, 0, 0);
                } else {
                    remoteViews.setViewVisibility(tg1.text2, 8);
                }
            }
            if (this.mBuilder.getWhenIfShowing() != 0) {
                z6 = z4;
            } else if (this.mBuilder.m) {
                i4 = tg1.chronometer;
                remoteViews.setViewVisibility(i4, 0);
                remoteViews.setLong(i4, "setBase", (SystemClock.elapsedRealtime() - System.currentTimeMillis()) + this.mBuilder.getWhenIfShowing());
                remoteViews.setBoolean(i4, "setStarted", true);
                z5 = this.mBuilder.n;
                if (z5) {
                    y.a(remoteViews, i4, z5);
                }
            } else {
                int i15 = tg1.time;
                remoteViews.setViewVisibility(i15, 0);
                remoteViews.setLong(i15, "setTime", this.mBuilder.getWhenIfShowing());
            }
            int i16 = tg1.right_side;
            if (z6) {
                i3 = 0;
            } else {
                i3 = 8;
            }
            remoteViews.setViewVisibility(i16, i3);
            remoteViews.setViewVisibility(tg1.line3, z3 ? 0 : 8);
            return remoteViews;
        }

        public final Bitmap b(int i, int i2, int i3, int i4) {
            int i5 = dg1.notification_icon_background;
            if (i4 == 0) {
                i4 = 0;
            }
            Bitmap bitmapCreateColoredBitmap = createColoredBitmap(i5, i4, i2);
            Canvas canvas = new Canvas(bitmapCreateColoredBitmap);
            Drawable drawableMutate = this.mBuilder.mContext.getResources().getDrawable(i).mutate();
            drawableMutate.setFilterBitmap(true);
            int i6 = (i2 - i3) / 2;
            int i7 = i3 + i6;
            drawableMutate.setBounds(i6, i6, i7, i7);
            drawableMutate.setColorFilter(new PorterDuffColorFilter(-1, PorterDuff.Mode.SRC_ATOP));
            drawableMutate.draw(canvas);
            return bitmapCreateColoredBitmap;
        }

        public Notification build() {
            Builder builder = this.mBuilder;
            if (builder != null) {
                return builder.build();
            }
            return null;
        }

        public void buildIntoRemoteViews(RemoteViews remoteViews, RemoteViews remoteViews2) {
            remoteViews.setViewVisibility(tg1.title, 8);
            remoteViews.setViewVisibility(tg1.text2, 8);
            remoteViews.setViewVisibility(tg1.text, 8);
            int i = tg1.notification_main_column;
            remoteViews.removeAllViews(i);
            remoteViews.addView(i, remoteViews2.clone());
            remoteViews.setViewVisibility(i, 0);
            Resources resources = this.mBuilder.mContext.getResources();
            int dimensionPixelSize = resources.getDimensionPixelSize(xf1.notification_top_pad);
            int dimensionPixelSize2 = resources.getDimensionPixelSize(xf1.notification_top_pad_large_text);
            float f = resources.getConfiguration().fontScale;
            if (f < 1.0f) {
                f = 1.0f;
            } else if (f > 1.3f) {
                f = 1.3f;
            }
            float f2 = (f - 1.0f) / 0.29999995f;
            remoteViews.setViewPadding(tg1.notification_main_column_container, 0, Math.round((f2 * dimensionPixelSize2) + ((1.0f - f2) * dimensionPixelSize)), 0, 0);
        }

        public void clearCompatExtraKeys(Bundle bundle) {
            bundle.remove(NotificationCompat.EXTRA_SUMMARY_TEXT);
            bundle.remove(NotificationCompat.EXTRA_TITLE_BIG);
            bundle.remove(NotificationCompat.EXTRA_COMPAT_TEMPLATE);
        }

        public boolean displayCustomViewInline() {
            return false;
        }

        public String getClassName() {
            return null;
        }

        public RemoteViews makeBigContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            return null;
        }

        public RemoteViews makeContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            return null;
        }

        public RemoteViews makeHeadsUpContentView(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
            return null;
        }

        public void restoreFromCompatExtras(Bundle bundle) {
            if (bundle.containsKey(NotificationCompat.EXTRA_SUMMARY_TEXT)) {
                this.b = bundle.getCharSequence(NotificationCompat.EXTRA_SUMMARY_TEXT);
                this.c = true;
            }
            this.a = bundle.getCharSequence(NotificationCompat.EXTRA_TITLE_BIG);
        }

        public void setBuilder(Builder builder) {
            if (this.mBuilder != builder) {
                this.mBuilder = builder;
                if (builder != null) {
                    builder.setStyle(this);
                }
            }
        }

        public void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        }

        public Bitmap createColoredBitmap(IconCompat iconCompat, int i) {
            return createColoredBitmap(iconCompat, i, 0);
        }

        private Bitmap createColoredBitmap(int i, int i2, int i3) {
            return createColoredBitmap(IconCompat.createWithResource(this.mBuilder.mContext, i), i2, i3);
        }

        public Bitmap createColoredBitmap(int i, int i2) {
            return createColoredBitmap(i, i2, 0);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Action {
        public static final int EMPHASIS_AUTO = 0;
        public static final int EMPHASIS_PRIMARY = 1;
        public static final int EMPHASIS_SECONDARY = 2;
        public static final int SEMANTIC_ACTION_ARCHIVE = 5;
        public static final int SEMANTIC_ACTION_CALL = 10;
        public static final int SEMANTIC_ACTION_DELETE = 4;
        public static final int SEMANTIC_ACTION_MARK_AS_READ = 2;
        public static final int SEMANTIC_ACTION_MARK_AS_UNREAD = 3;
        public static final int SEMANTIC_ACTION_MUTE = 6;
        public static final int SEMANTIC_ACTION_NONE = 0;
        public static final int SEMANTIC_ACTION_PAUSE = 14;
        public static final int SEMANTIC_ACTION_PLAY = 13;
        public static final int SEMANTIC_ACTION_REPLY = 1;
        public static final int SEMANTIC_ACTION_STOP = 15;
        public static final int SEMANTIC_ACTION_THUMBS_DOWN = 9;
        public static final int SEMANTIC_ACTION_THUMBS_UP = 8;
        public static final int SEMANTIC_ACTION_UNMUTE = 7;
        public static final int STYLE_AUTO = 0;
        public static final int STYLE_ICON_AND_TEXT = 2;
        public static final int STYLE_ICON_ONLY = 3;
        public static final int STYLE_TEXT_ONLY = 1;
        public final Bundle a;
        public PendingIntent actionIntent;
        public IconCompat b;
        public final RemoteInput[] c;
        public final RemoteInput[] d;
        public final boolean e;
        public final boolean f;
        public final int g;
        public final boolean h;
        public final int i;

        @Deprecated
        public int icon;
        public final int j;
        public final boolean k;
        public CharSequence title;

        public Action(IconCompat iconCompat, CharSequence charSequence, PendingIntent pendingIntent, Bundle bundle, RemoteInput[] remoteInputArr, RemoteInput[] remoteInputArr2, boolean z, int i, boolean z2, boolean z3, int i2, int i3, boolean z4) {
            this.f = true;
            this.b = iconCompat;
            if (iconCompat != null && iconCompat.getType() == 2) {
                this.icon = iconCompat.getResId();
            }
            this.title = Builder.limitCharSequenceLength(charSequence);
            this.actionIntent = pendingIntent;
            this.a = bundle == null ? new Bundle() : bundle;
            this.c = remoteInputArr;
            this.d = remoteInputArr2;
            this.e = z;
            this.g = i;
            this.f = z2;
            this.h = z3;
            this.i = i2;
            this.j = i3;
            this.k = z4;
        }

        public PendingIntent getActionIntent() {
            return this.actionIntent;
        }

        public boolean getAllowGeneratedReplies() {
            return this.e;
        }

        public RemoteInput[] getDataOnlyRemoteInputs() {
            return this.d;
        }

        public int getEmphasisHint() {
            return this.i;
        }

        public Bundle getExtras() {
            return this.a;
        }

        @Deprecated
        public int getIcon() {
            return this.icon;
        }

        public IconCompat getIconCompat() {
            int i;
            IconCompat iconCompat = this.b;
            if (iconCompat != null || (i = this.icon) == 0) {
                return iconCompat;
            }
            IconCompat iconCompatCreateWithResource = IconCompat.createWithResource(null, "", i);
            this.b = iconCompatCreateWithResource;
            return iconCompatCreateWithResource;
        }

        public RemoteInput[] getRemoteInputs() {
            return this.c;
        }

        public int getSemanticAction() {
            return this.g;
        }

        public boolean getShowsUserInterface() {
            return this.f;
        }

        public int getStyleHint() {
            return this.j;
        }

        public CharSequence getTitle() {
            return this.title;
        }

        public boolean isAuthenticationRequired() {
            return this.k;
        }

        public boolean isContextual() {
            return this.h;
        }

        public Action(IconCompat iconCompat, CharSequence charSequence, PendingIntent pendingIntent) {
            this(iconCompat, charSequence, pendingIntent, new Bundle(), (RemoteInput[]) null, (RemoteInput[]) null, true, 0, true, false, 0, 0, false);
        }

        public Action(int i, CharSequence charSequence, PendingIntent pendingIntent, Bundle bundle, RemoteInput[] remoteInputArr, RemoteInput[] remoteInputArr2, boolean z, int i2, boolean z2, boolean z3, int i3, int i4, boolean z4) {
            this(i != 0 ? IconCompat.createWithResource(null, "", i) : null, charSequence, pendingIntent, bundle, remoteInputArr, remoteInputArr2, z, i2, z2, z3, i3, i4, z4);
        }

        public Action(int i, CharSequence charSequence, PendingIntent pendingIntent) {
            this(i != 0 ? IconCompat.createWithResource(null, "", i) : null, charSequence, pendingIntent);
        }
    }
}
