package androidx.activity.result.contract;

import android.content.Context;
import android.content.Intent;
import android.content.pm.ActivityInfo;
import android.content.pm.ResolveInfo;
import android.media.ApplicationMediaCapabilities;
import android.net.Uri;
import android.os.Build;
import android.provider.MediaStore;
import androidx.activity.result.PickVisualMediaRequest;
import defpackage.b50;
import defpackage.e3;
import defpackage.jj1;
import defpackage.my1;
import defpackage.qw;
import defpackage.uo;
import defpackage.x40;
import defpackage.y40;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityResultContracts {
    private ActivityResultContracts() {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PickVisualMedia extends ActivityResultContract<PickVisualMediaRequest, Uri> {
        public static final String ACTION_SYSTEM_FALLBACK_PICK_IMAGES = "androidx.activity.result.contract.action.PICK_IMAGES";
        public static final c Companion = new c();
        public static final String EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_ACCENT_COLOR = "androidx.activity.result.contract.extra.PICK_IMAGES_ACCENT_COLOR";
        public static final String EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_IN_ORDER = "androidx.activity.result.contract.extra.PICK_IMAGES_IN_ORDER";
        public static final String EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_LAUNCH_TAB = "androidx.activity.result.contract.extra.PICK_IMAGES_LAUNCH_TAB";
        public static final String EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_MAX = "androidx.activity.result.contract.extra.PICK_IMAGES_MAX";
        public static final String GMS_ACTION_PICK_IMAGES = "com.google.android.gms.provider.action.PICK_IMAGES";
        public static final String GMS_EXTRA_PICK_IMAGES_MAX = "com.google.android.gms.provider.extra.PICK_IMAGES_MAX";

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class MediaCapabilities {
            public static final g Companion = new g();
            public static final int TYPE_DOLBY_VISION = 3;
            public static final int TYPE_HDR10 = 1;
            public static final int TYPE_HDR10_PLUS = 2;
            public static final int TYPE_HLG10 = 0;
            public final b50 a = b50.INSTANCE;

            public final ApplicationMediaCapabilities a() {
                ApplicationMediaCapabilities.Builder builder = new ApplicationMediaCapabilities.Builder();
                builder.addSupportedVideoMimeType("video/hevc");
                this.a.getClass();
                x40.INSTANCE.getClass();
                ApplicationMediaCapabilities applicationMediaCapabilitiesBuild = builder.build();
                applicationMediaCapabilitiesBuild.getClass();
                return applicationMediaCapabilitiesBuild;
            }

            public final Set<Integer> getSupportedHdrTypes() {
                return this.a;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public interface VisualMediaType {
        }

        public static final boolean isPhotoPickerAvailable(Context context) {
            Companion.getClass();
            context.getClass();
            return c.c() || c.a(context) != null;
        }

        @Override // androidx.activity.result.contract.ActivityResultContract
        public Intent createIntent(Context context, PickVisualMediaRequest pickVisualMediaRequest) {
            MediaCapabilities mediaCapabilitiesForTranscoding;
            context.getClass();
            pickVisualMediaRequest.getClass();
            Companion.getClass();
            if (c.c()) {
                Intent intent = new Intent("android.provider.action.PICK_IMAGES");
                intent.setType(c.b(pickVisualMediaRequest.getMediaType()));
                intent.putExtra("android.provider.extra.PICK_IMAGES_LAUNCH_TAB", pickVisualMediaRequest.getDefaultTab().getValue());
                if (pickVisualMediaRequest.isCustomAccentColorApplied()) {
                    intent.putExtra("android.provider.extra.PICK_IMAGES_ACCENT_COLOR", pickVisualMediaRequest.getAccentColor());
                }
                if (Build.VERSION.SDK_INT >= 33 && (mediaCapabilitiesForTranscoding = pickVisualMediaRequest.getMediaCapabilitiesForTranscoding()) != null) {
                    intent.putExtra("android.provider.extra.MEDIA_CAPABILITIES", mediaCapabilitiesForTranscoding.a());
                }
                return intent;
            }
            if (c.a(context) == null) {
                Intent intent2 = new Intent("android.intent.action.OPEN_DOCUMENT");
                intent2.setType(c.b(pickVisualMediaRequest.getMediaType()));
                if (intent2.getType() == null) {
                    intent2.setType("*/*");
                    intent2.putExtra("android.intent.extra.MIME_TYPES", new String[]{"image/*", "video/*"});
                }
                return intent2;
            }
            ResolveInfo resolveInfoA = c.a(context);
            if (resolveInfoA == null) {
                my1.k("Required value was null.");
                return null;
            }
            ActivityInfo activityInfo = resolveInfoA.activityInfo;
            Intent intent3 = new Intent(ACTION_SYSTEM_FALLBACK_PICK_IMAGES);
            intent3.setClassName(activityInfo.applicationInfo.packageName, activityInfo.name);
            intent3.setType(c.b(pickVisualMediaRequest.getMediaType()));
            intent3.putExtra(EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_LAUNCH_TAB, pickVisualMediaRequest.getDefaultTab().getValue());
            if (pickVisualMediaRequest.isCustomAccentColorApplied()) {
                intent3.putExtra(EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_ACCENT_COLOR, pickVisualMediaRequest.getAccentColor());
            }
            return intent3;
        }

        @Override // androidx.activity.result.contract.ActivityResultContract
        public final ActivityResultContract.SynchronousResult<Uri> getSynchronousResult(Context context, PickVisualMediaRequest pickVisualMediaRequest) {
            context.getClass();
            pickVisualMediaRequest.getClass();
            return null;
        }

        /* JADX WARN: Can't rename method to resolve collision */
        @Override // androidx.activity.result.contract.ActivityResultContract
        public final Uri parseResult(int i, Intent intent) {
            if (i != -1) {
                intent = null;
            }
            if (intent == null) {
                return null;
            }
            Uri data = intent.getData();
            if (data != null) {
                return data;
            }
            a.Companion.getClass();
            return (Uri) uo.H(e3.a(intent));
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static abstract class DefaultTab {
            public /* synthetic */ DefaultTab(int i) {
                this();
            }

            public abstract int getValue();

            private DefaultTab() {
            }
        }

        public static final boolean isPhotoPickerAvailable() {
            Companion.getClass();
            return c.c();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PickMultipleVisualMedia extends ActivityResultContract<PickVisualMediaRequest, List<Uri>> {
        public static final b Companion = new b();
        public final int a;

        /* JADX WARN: Illegal instructions before constructor call */
        public PickMultipleVisualMedia(int i, int i2, qw qwVar) {
            if ((i2 & 1) != 0) {
                Companion.getClass();
                PickVisualMedia.Companion.getClass();
                i = c.c() ? MediaStore.getPickImagesMaxLimit() : Integer.MAX_VALUE;
            }
            this(i);
        }

        @Override // androidx.activity.result.contract.ActivityResultContract
        public Intent createIntent(Context context, PickVisualMediaRequest pickVisualMediaRequest) {
            PickVisualMedia.MediaCapabilities mediaCapabilitiesForTranscoding;
            context.getClass();
            pickVisualMediaRequest.getClass();
            PickVisualMedia.Companion.getClass();
            boolean zC = c.c();
            int i = this.a;
            if (zC) {
                Intent intent = new Intent("android.provider.action.PICK_IMAGES");
                intent.setType(c.b(pickVisualMediaRequest.getMediaType()));
                int iMin = Math.min(i, pickVisualMediaRequest.getMaxItems());
                if (iMin <= 1 || iMin > MediaStore.getPickImagesMaxLimit()) {
                    jj1.h("Max items must be greater than 1 and lesser than or equal to MediaStore.getPickImagesMaxLimit()");
                    return null;
                }
                intent.putExtra("android.provider.extra.PICK_IMAGES_MAX", iMin);
                intent.putExtra("android.provider.extra.PICK_IMAGES_LAUNCH_TAB", pickVisualMediaRequest.getDefaultTab().getValue());
                intent.putExtra("android.provider.extra.PICK_IMAGES_IN_ORDER", pickVisualMediaRequest.isOrderedSelection());
                if (pickVisualMediaRequest.isCustomAccentColorApplied()) {
                    intent.putExtra("android.provider.extra.PICK_IMAGES_ACCENT_COLOR", pickVisualMediaRequest.getAccentColor());
                }
                if (Build.VERSION.SDK_INT >= 33 && (mediaCapabilitiesForTranscoding = pickVisualMediaRequest.getMediaCapabilitiesForTranscoding()) != null) {
                    intent.putExtra("android.provider.extra.MEDIA_CAPABILITIES", mediaCapabilitiesForTranscoding.a());
                }
                return intent;
            }
            if (c.a(context) == null) {
                Intent intent2 = new Intent("android.intent.action.OPEN_DOCUMENT");
                intent2.setType(c.b(pickVisualMediaRequest.getMediaType()));
                intent2.putExtra("android.intent.extra.ALLOW_MULTIPLE", true);
                if (intent2.getType() == null) {
                    intent2.setType("*/*");
                    intent2.putExtra("android.intent.extra.MIME_TYPES", new String[]{"image/*", "video/*"});
                }
                return intent2;
            }
            ResolveInfo resolveInfoA = c.a(context);
            if (resolveInfoA == null) {
                my1.k("Required value was null.");
                return null;
            }
            ActivityInfo activityInfo = resolveInfoA.activityInfo;
            Intent intent3 = new Intent(PickVisualMedia.ACTION_SYSTEM_FALLBACK_PICK_IMAGES);
            intent3.setClassName(activityInfo.applicationInfo.packageName, activityInfo.name);
            intent3.setType(c.b(pickVisualMediaRequest.getMediaType()));
            int iMin2 = Math.min(i, pickVisualMediaRequest.getMaxItems());
            if (iMin2 <= 1) {
                jj1.h("Max items must be greater than 1");
                return null;
            }
            intent3.putExtra(PickVisualMedia.EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_MAX, iMin2);
            intent3.putExtra(PickVisualMedia.EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_LAUNCH_TAB, pickVisualMediaRequest.getDefaultTab().getValue());
            intent3.putExtra(PickVisualMedia.EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_IN_ORDER, pickVisualMediaRequest.isOrderedSelection());
            if (pickVisualMediaRequest.isCustomAccentColorApplied()) {
                intent3.putExtra(PickVisualMedia.EXTRA_SYSTEM_FALLBACK_PICK_IMAGES_ACCENT_COLOR, pickVisualMediaRequest.getAccentColor());
            }
            return intent3;
        }

        @Override // androidx.activity.result.contract.ActivityResultContract
        public final ActivityResultContract.SynchronousResult<List<Uri>> getSynchronousResult(Context context, PickVisualMediaRequest pickVisualMediaRequest) {
            context.getClass();
            pickVisualMediaRequest.getClass();
            return null;
        }

        @Override // androidx.activity.result.contract.ActivityResultContract
        public final List<Uri> parseResult(int i, Intent intent) {
            if (i != -1) {
                intent = null;
            }
            if (intent != null) {
                a.Companion.getClass();
                List<Uri> listA = e3.a(intent);
                if (listA != null) {
                    return listA;
                }
            }
            return y40.INSTANCE;
        }

        public PickMultipleVisualMedia(int i) {
            this.a = i;
            if (i > 1) {
                return;
            }
            jj1.h("Max items must be higher than 1");
            throw null;
        }

        public PickMultipleVisualMedia() {
            this(0, 1, null);
        }
    }
}
