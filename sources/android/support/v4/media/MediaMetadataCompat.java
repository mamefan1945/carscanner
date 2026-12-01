package android.support.v4.media;

import android.graphics.Bitmap;
import android.media.MediaMetadata;
import android.media.Rating;
import android.net.Uri;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.v4.media.session.MediaSessionCompat;
import android.text.TextUtils;
import android.util.Log;
import defpackage.b2;
import defpackage.ib;
import defpackage.jj1;
import defpackage.qh;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class MediaMetadataCompat implements Parcelable {
    public static final Parcelable.Creator<MediaMetadataCompat> CREATOR;
    public static final String METADATA_KEY_ADVERTISEMENT = "android.media.metadata.ADVERTISEMENT";
    public static final String METADATA_KEY_ALBUM = "android.media.metadata.ALBUM";
    public static final String METADATA_KEY_ALBUM_ART = "android.media.metadata.ALBUM_ART";
    public static final String METADATA_KEY_ALBUM_ARTIST = "android.media.metadata.ALBUM_ARTIST";
    public static final String METADATA_KEY_ALBUM_ART_URI = "android.media.metadata.ALBUM_ART_URI";
    public static final String METADATA_KEY_ART = "android.media.metadata.ART";
    public static final String METADATA_KEY_ARTIST = "android.media.metadata.ARTIST";
    public static final String METADATA_KEY_ART_URI = "android.media.metadata.ART_URI";
    public static final String METADATA_KEY_AUTHOR = "android.media.metadata.AUTHOR";
    public static final String METADATA_KEY_BT_FOLDER_TYPE = "android.media.metadata.BT_FOLDER_TYPE";
    public static final String METADATA_KEY_COMPILATION = "android.media.metadata.COMPILATION";
    public static final String METADATA_KEY_COMPOSER = "android.media.metadata.COMPOSER";
    public static final String METADATA_KEY_DATE = "android.media.metadata.DATE";
    public static final String METADATA_KEY_DISC_NUMBER = "android.media.metadata.DISC_NUMBER";
    public static final String METADATA_KEY_DISPLAY_DESCRIPTION = "android.media.metadata.DISPLAY_DESCRIPTION";
    public static final String METADATA_KEY_DISPLAY_ICON = "android.media.metadata.DISPLAY_ICON";
    public static final String METADATA_KEY_DISPLAY_ICON_URI = "android.media.metadata.DISPLAY_ICON_URI";
    public static final String METADATA_KEY_DISPLAY_SUBTITLE = "android.media.metadata.DISPLAY_SUBTITLE";
    public static final String METADATA_KEY_DISPLAY_TITLE = "android.media.metadata.DISPLAY_TITLE";
    public static final String METADATA_KEY_DOWNLOAD_STATUS = "android.media.metadata.DOWNLOAD_STATUS";
    public static final String METADATA_KEY_DURATION = "android.media.metadata.DURATION";
    public static final String METADATA_KEY_GENRE = "android.media.metadata.GENRE";
    public static final String METADATA_KEY_MEDIA_ID = "android.media.metadata.MEDIA_ID";
    public static final String METADATA_KEY_MEDIA_URI = "android.media.metadata.MEDIA_URI";
    public static final String METADATA_KEY_NUM_TRACKS = "android.media.metadata.NUM_TRACKS";
    public static final String METADATA_KEY_RATING = "android.media.metadata.RATING";
    public static final String METADATA_KEY_TITLE = "android.media.metadata.TITLE";
    public static final String METADATA_KEY_TRACK_NUMBER = "android.media.metadata.TRACK_NUMBER";
    public static final String METADATA_KEY_USER_RATING = "android.media.metadata.USER_RATING";
    public static final String METADATA_KEY_WRITER = "android.media.metadata.WRITER";
    public static final String METADATA_KEY_YEAR = "android.media.metadata.YEAR";
    public static final ib d;
    public static final String[] e;
    public static final String[] f;
    public static final String[] g;
    public final Bundle a;
    public MediaMetadata b;
    public MediaDescriptionCompat c;

    static {
        ib ibVar = new ib(0);
        d = ibVar;
        ibVar.put(METADATA_KEY_TITLE, 1);
        ibVar.put(METADATA_KEY_ARTIST, 1);
        ibVar.put(METADATA_KEY_DURATION, 0);
        ibVar.put(METADATA_KEY_ALBUM, 1);
        ibVar.put(METADATA_KEY_AUTHOR, 1);
        ibVar.put(METADATA_KEY_WRITER, 1);
        ibVar.put(METADATA_KEY_COMPOSER, 1);
        ibVar.put(METADATA_KEY_COMPILATION, 1);
        ibVar.put(METADATA_KEY_DATE, 1);
        ibVar.put(METADATA_KEY_YEAR, 0);
        ibVar.put(METADATA_KEY_GENRE, 1);
        ibVar.put(METADATA_KEY_TRACK_NUMBER, 0);
        ibVar.put(METADATA_KEY_NUM_TRACKS, 0);
        ibVar.put(METADATA_KEY_DISC_NUMBER, 0);
        ibVar.put(METADATA_KEY_ALBUM_ARTIST, 1);
        ibVar.put(METADATA_KEY_ART, 2);
        ibVar.put(METADATA_KEY_ART_URI, 1);
        ibVar.put(METADATA_KEY_ALBUM_ART, 2);
        ibVar.put(METADATA_KEY_ALBUM_ART_URI, 1);
        ibVar.put(METADATA_KEY_USER_RATING, 3);
        ibVar.put(METADATA_KEY_RATING, 3);
        ibVar.put(METADATA_KEY_DISPLAY_TITLE, 1);
        ibVar.put(METADATA_KEY_DISPLAY_SUBTITLE, 1);
        ibVar.put(METADATA_KEY_DISPLAY_DESCRIPTION, 1);
        ibVar.put(METADATA_KEY_DISPLAY_ICON, 2);
        ibVar.put(METADATA_KEY_DISPLAY_ICON_URI, 1);
        ibVar.put(METADATA_KEY_MEDIA_ID, 1);
        ibVar.put(METADATA_KEY_BT_FOLDER_TYPE, 0);
        ibVar.put(METADATA_KEY_MEDIA_URI, 1);
        ibVar.put("android.media.metadata.ADVERTISEMENT", 0);
        ibVar.put(METADATA_KEY_DOWNLOAD_STATUS, 0);
        e = new String[]{METADATA_KEY_TITLE, METADATA_KEY_ARTIST, METADATA_KEY_ALBUM, METADATA_KEY_ALBUM_ARTIST, METADATA_KEY_WRITER, METADATA_KEY_AUTHOR, METADATA_KEY_COMPOSER};
        f = new String[]{METADATA_KEY_DISPLAY_ICON, METADATA_KEY_ART, METADATA_KEY_ALBUM_ART};
        g = new String[]{METADATA_KEY_DISPLAY_ICON_URI, METADATA_KEY_ART_URI, METADATA_KEY_ALBUM_ART_URI};
        CREATOR = new qh((byte) 9);
    }

    public MediaMetadataCompat(Parcel parcel) {
        this.a = parcel.readBundle(MediaSessionCompat.class.getClassLoader());
    }

    public static MediaMetadataCompat fromMediaMetadata(Object obj) {
        if (obj == null) {
            return null;
        }
        Parcel parcelObtain = Parcel.obtain();
        MediaMetadata mediaMetadata = (MediaMetadata) obj;
        mediaMetadata.writeToParcel(parcelObtain, 0);
        parcelObtain.setDataPosition(0);
        MediaMetadataCompat mediaMetadataCompatCreateFromParcel = CREATOR.createFromParcel(parcelObtain);
        parcelObtain.recycle();
        mediaMetadataCompatCreateFromParcel.b = mediaMetadata;
        return mediaMetadataCompatCreateFromParcel;
    }

    public boolean containsKey(String str) {
        return this.a.containsKey(str);
    }

    @Override // android.os.Parcelable
    public int describeContents() {
        return 0;
    }

    public Bitmap getBitmap(String str) {
        try {
            return (Bitmap) this.a.getParcelable(str);
        } catch (Exception e2) {
            Log.w("MediaMetadata", "Failed to retrieve a key as Bitmap.", e2);
            return null;
        }
    }

    public Bundle getBundle() {
        return new Bundle(this.a);
    }

    public MediaDescriptionCompat getDescription() {
        Bitmap bitmap;
        Uri uri;
        MediaDescriptionCompat mediaDescriptionCompat = this.c;
        if (mediaDescriptionCompat != null) {
            return mediaDescriptionCompat;
        }
        String string = getString(METADATA_KEY_MEDIA_ID);
        CharSequence[] charSequenceArr = new CharSequence[3];
        CharSequence text = getText(METADATA_KEY_DISPLAY_TITLE);
        if (TextUtils.isEmpty(text)) {
            int i = 0;
            int i2 = 0;
            while (i < 3) {
                String[] strArr = e;
                if (i2 >= strArr.length) {
                    break;
                }
                int i3 = i2 + 1;
                CharSequence text2 = getText(strArr[i2]);
                if (!TextUtils.isEmpty(text2)) {
                    charSequenceArr[i] = text2;
                    i++;
                }
                i2 = i3;
            }
        } else {
            charSequenceArr[0] = text;
            charSequenceArr[1] = getText(METADATA_KEY_DISPLAY_SUBTITLE);
            charSequenceArr[2] = getText(METADATA_KEY_DISPLAY_DESCRIPTION);
        }
        int i4 = 0;
        while (true) {
            String[] strArr2 = f;
            if (i4 >= strArr2.length) {
                bitmap = null;
                break;
            }
            bitmap = getBitmap(strArr2[i4]);
            if (bitmap != null) {
                break;
            }
            i4++;
        }
        int i5 = 0;
        while (true) {
            String[] strArr3 = g;
            if (i5 >= strArr3.length) {
                uri = null;
                break;
            }
            String string2 = getString(strArr3[i5]);
            if (!TextUtils.isEmpty(string2)) {
                uri = Uri.parse(string2);
                break;
            }
            i5++;
        }
        String string3 = getString(METADATA_KEY_MEDIA_URI);
        Uri uri2 = TextUtils.isEmpty(string3) ? null : Uri.parse(string3);
        MediaDescriptionCompat.Builder builder = new MediaDescriptionCompat.Builder();
        builder.setMediaId(string);
        builder.setTitle(charSequenceArr[0]);
        builder.setSubtitle(charSequenceArr[1]);
        builder.setDescription(charSequenceArr[2]);
        builder.setIconBitmap(bitmap);
        builder.setIconUri(uri);
        builder.setMediaUri(uri2);
        Bundle bundle = new Bundle();
        Bundle bundle2 = this.a;
        if (bundle2.containsKey(METADATA_KEY_BT_FOLDER_TYPE)) {
            bundle.putLong(MediaDescriptionCompat.EXTRA_BT_FOLDER_TYPE, getLong(METADATA_KEY_BT_FOLDER_TYPE));
        }
        if (bundle2.containsKey(METADATA_KEY_DOWNLOAD_STATUS)) {
            bundle.putLong(MediaDescriptionCompat.EXTRA_DOWNLOAD_STATUS, getLong(METADATA_KEY_DOWNLOAD_STATUS));
        }
        if (!bundle.isEmpty()) {
            builder.setExtras(bundle);
        }
        MediaDescriptionCompat mediaDescriptionCompatBuild = builder.build();
        this.c = mediaDescriptionCompatBuild;
        return mediaDescriptionCompatBuild;
    }

    public long getLong(String str) {
        return this.a.getLong(str, 0L);
    }

    public Object getMediaMetadata() {
        MediaMetadata mediaMetadata = this.b;
        if (mediaMetadata != null) {
            return mediaMetadata;
        }
        MediaMetadata.Builder builder = new MediaMetadata.Builder();
        Bundle bundle = this.a;
        for (String str : bundle.keySet()) {
            Integer num = (Integer) d.get(str);
            if (num == null) {
                num = -1;
            }
            int iIntValue = num.intValue();
            if (iIntValue == 0) {
                builder.putLong(str, bundle.getLong(str, 0L));
            } else if (iIntValue == 1) {
                builder.putText(str, bundle.getCharSequence(str));
            } else if (iIntValue == 2) {
                builder.putBitmap(str, (Bitmap) bundle.getParcelable(str));
            } else if (iIntValue != 3) {
                Object obj = bundle.get(str);
                if (obj == null || (obj instanceof CharSequence)) {
                    builder.putText(str, (CharSequence) obj);
                } else if (obj instanceof Long) {
                    builder.putLong(str, ((Long) obj).longValue());
                } else if (obj instanceof Bitmap) {
                    builder.putBitmap(str, (Bitmap) obj);
                } else if (obj instanceof Rating) {
                    builder.putRating(str, (Rating) obj);
                }
            } else {
                builder.putRating(str, (Rating) bundle.getParcelable(str));
            }
        }
        MediaMetadata mediaMetadataBuild = builder.build();
        this.b = mediaMetadataBuild;
        return mediaMetadataBuild;
    }

    public RatingCompat getRating(String str) {
        try {
            return RatingCompat.fromRating(this.a.getParcelable(str));
        } catch (Exception e2) {
            Log.w("MediaMetadata", "Failed to retrieve a key as Rating.", e2);
            return null;
        }
    }

    public String getString(String str) {
        CharSequence charSequence = this.a.getCharSequence(str);
        if (charSequence != null) {
            return charSequence.toString();
        }
        return null;
    }

    public CharSequence getText(String str) {
        return this.a.getCharSequence(str);
    }

    public Set<String> keySet() {
        return this.a.keySet();
    }

    public int size() {
        return this.a.size();
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeBundle(this.a);
    }

    public MediaMetadataCompat(Bundle bundle) {
        Bundle bundle2 = new Bundle(bundle);
        this.a = bundle2;
        MediaSessionCompat.ensureClassLoader(bundle2);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class Builder {
        public final Bundle a;

        public Builder(MediaMetadataCompat mediaMetadataCompat, int i) {
            this(mediaMetadataCompat);
            for (String str : this.a.keySet()) {
                Object obj = this.a.get(str);
                if (obj instanceof Bitmap) {
                    Bitmap bitmap = (Bitmap) obj;
                    if (bitmap.getHeight() > i || bitmap.getWidth() > i) {
                        float f = i;
                        float fMin = Math.min(f / bitmap.getWidth(), f / bitmap.getHeight());
                        putBitmap(str, Bitmap.createScaledBitmap(bitmap, (int) (bitmap.getWidth() * fMin), (int) (bitmap.getHeight() * fMin), true));
                    }
                }
            }
        }

        public MediaMetadataCompat build() {
            return new MediaMetadataCompat(this.a);
        }

        public Builder putBitmap(String str, Bitmap bitmap) {
            ib ibVar = MediaMetadataCompat.d;
            if (!ibVar.containsKey(str) || ((Integer) ibVar.get(str)).intValue() == 2) {
                this.a.putParcelable(str, bitmap);
                return this;
            }
            jj1.h(b2.q("The ", str, " key cannot be used to put a Bitmap"));
            return null;
        }

        public Builder putLong(String str, long j) {
            ib ibVar = MediaMetadataCompat.d;
            if (!ibVar.containsKey(str) || ((Integer) ibVar.get(str)).intValue() == 0) {
                this.a.putLong(str, j);
                return this;
            }
            jj1.h(b2.q("The ", str, " key cannot be used to put a long"));
            return null;
        }

        public Builder putRating(String str, RatingCompat ratingCompat) {
            ib ibVar = MediaMetadataCompat.d;
            if (ibVar.containsKey(str) && ((Integer) ibVar.get(str)).intValue() != 3) {
                jj1.h(b2.q("The ", str, " key cannot be used to put a Rating"));
                return null;
            }
            this.a.putParcelable(str, (Parcelable) ratingCompat.getRating());
            return this;
        }

        public Builder putString(String str, String str2) {
            ib ibVar = MediaMetadataCompat.d;
            if (!ibVar.containsKey(str) || ((Integer) ibVar.get(str)).intValue() == 1) {
                this.a.putCharSequence(str, str2);
                return this;
            }
            jj1.h(b2.q("The ", str, " key cannot be used to put a String"));
            return null;
        }

        public Builder putText(String str, CharSequence charSequence) {
            ib ibVar = MediaMetadataCompat.d;
            if (!ibVar.containsKey(str) || ((Integer) ibVar.get(str)).intValue() == 1) {
                this.a.putCharSequence(str, charSequence);
                return this;
            }
            jj1.h(b2.q("The ", str, " key cannot be used to put a CharSequence"));
            return null;
        }

        public Builder(MediaMetadataCompat mediaMetadataCompat) {
            Bundle bundle = new Bundle(mediaMetadataCompat.a);
            this.a = bundle;
            MediaSessionCompat.ensureClassLoader(bundle);
        }

        public Builder() {
            this.a = new Bundle();
        }
    }
}
