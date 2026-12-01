package androidx.emoji2.text;

import android.content.Context;
import android.os.Bundle;
import android.os.Handler;
import android.text.Editable;
import android.text.Selection;
import android.text.Spannable;
import android.text.SpannableString;
import android.text.Spanned;
import android.text.method.MetaKeyKeyListener;
import android.view.KeyEvent;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import defpackage.e8;
import defpackage.e92;
import defpackage.eb;
import defpackage.gw;
import defpackage.jb;
import defpackage.k2;
import defpackage.k40;
import defpackage.lq;
import defpackage.nc1;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.Executor;
import java.util.concurrent.locks.ReentrantReadWriteLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class EmojiCompat {
    public static final String EDITOR_INFO_METAVERSION_KEY = "android.support.text.emoji.emojiCompat_metadataVersion";
    public static final String EDITOR_INFO_REPLACE_ALL_KEY = "android.support.text.emoji.emojiCompat_replaceAll";
    public static final int EMOJI_FALLBACK = 2;
    public static final int EMOJI_SUPPORTED = 1;
    public static final int EMOJI_UNSUPPORTED = 0;
    public static final int LOAD_STATE_DEFAULT = 3;
    public static final int LOAD_STATE_FAILED = 2;
    public static final int LOAD_STATE_LOADING = 0;
    public static final int LOAD_STATE_SUCCEEDED = 1;
    public static final int LOAD_STRATEGY_DEFAULT = 0;
    public static final int LOAD_STRATEGY_MANUAL = 1;
    public static final int REPLACE_STRATEGY_ALL = 1;
    public static final int REPLACE_STRATEGY_DEFAULT = 0;
    public static final int REPLACE_STRATEGY_NON_EXISTENT = 2;
    public static final Object n = new Object();
    public static final Object o = new Object();
    public static volatile EmojiCompat p;
    public static volatile boolean q;
    public final ReentrantReadWriteLock a;
    public final jb b;
    public volatile byte c;
    public final c d;
    public final MetadataRepoLoader e;
    public final SpanFactory f;
    public final boolean g;
    public final boolean h;
    public final int[] i;
    public final boolean j;
    public final int k;
    public final int l;
    public final GlyphChecker m;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface CodepointSequenceMatchResult {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DefaultSpanFactory implements SpanFactory {
        @Override // androidx.emoji2.text.EmojiCompat.SpanFactory
        public EmojiSpan createSpan(TypefaceEmojiRasterizer typefaceEmojiRasterizer) {
            return new TypefaceEmojiSpan(typefaceEmojiRasterizer);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface GlyphChecker {
        boolean a(CharSequence charSequence, int i, int i2);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface LoadStrategy {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface MetadataRepoLoader {
        void a(MetadataRepoLoaderCallback metadataRepoLoaderCallback);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class MetadataRepoLoaderCallback {
        public abstract void onFailed(Throwable th);

        public abstract void onLoaded(MetadataRepo metadataRepo);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface ReplaceStrategy {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface SpanFactory {
        EmojiSpan createSpan(TypefaceEmojiRasterizer typefaceEmojiRasterizer);
    }

    public EmojiCompat(Config config) {
        ReentrantReadWriteLock reentrantReadWriteLock = new ReentrantReadWriteLock();
        this.a = reentrantReadWriteLock;
        this.c = (byte) 3;
        this.g = config.c;
        this.h = config.d;
        this.i = config.e;
        this.j = config.g;
        this.k = config.h;
        MetadataRepoLoader metadataRepoLoader = config.a;
        this.e = metadataRepoLoader;
        int i = config.i;
        this.l = i;
        this.m = config.j;
        jb jbVar = new jb(0);
        this.b = jbVar;
        SpanFactory spanFactory = config.b;
        this.f = spanFactory == null ? new DefaultSpanFactory() : spanFactory;
        jb jbVar2 = config.f;
        if (jbVar2 != null && !jbVar2.isEmpty()) {
            jbVar.addAll(config.f);
        }
        c cVar = new c(this);
        this.d = cVar;
        reentrantReadWriteLock.writeLock().lock();
        if (i == 0) {
            try {
                this.c = (byte) 0;
            } catch (Throwable th) {
                this.a.writeLock().unlock();
                throw th;
            }
        }
        reentrantReadWriteLock.writeLock().unlock();
        if (getLoadState() == 0) {
            try {
                metadataRepoLoader.a(new b(cVar));
            } catch (Throwable th2) {
                b(th2);
            }
        }
    }

    public static EmojiCompat get() {
        EmojiCompat emojiCompat;
        synchronized (n) {
            emojiCompat = p;
            nc1.g("EmojiCompat is not initialized.\n\nYou must initialize EmojiCompat prior to referencing the EmojiCompat instance.\n\nThe most likely cause of this error is disabling the EmojiCompatInitializer\neither explicitly in AndroidManifest.xml, or by including\nandroidx.emoji2:emoji2-bundled.\n\nAutomatic initialization is typically performed by EmojiCompatInitializer. If\nyou are not expecting to initialize EmojiCompat manually in your application,\nplease check to ensure it has not been removed from your APK's manifest. You can\ndo this in Android Studio using Build > Analyze APK.\n\nIn the APK Analyzer, ensure that the startup entry for\nEmojiCompatInitializer and InitializationProvider is present in\n AndroidManifest.xml. If it is missing or contains tools:node=\"remove\", and you\nintend to use automatic configuration, verify:\n\n  1. Your application does not include emoji2-bundled\n  2. All modules do not contain an exclusion manifest rule for\n     EmojiCompatInitializer or InitializationProvider. For more information\n     about manifest exclusions see the documentation for the androidx startup\n     library.\n\nIf you intend to use emoji2-bundled, please call EmojiCompat.init. You can\nlearn more in the documentation for BundledEmojiCompatConfig.\n\nIf you intended to perform manual configuration, it is recommended that you call\nEmojiCompat.init immediately on application startup.\n\nIf you still cannot resolve this issue, please open a bug with your specific\nconfiguration to help improve error message.", emojiCompat != null);
        }
        return emojiCompat;
    }

    public static boolean handleDeleteSurroundingText(InputConnection inputConnection, Editable editable, int i, int i2, boolean z) {
        int iMin;
        if (editable != null && inputConnection != null && i >= 0 && i2 >= 0) {
            int selectionStart = Selection.getSelectionStart(editable);
            int selectionEnd = Selection.getSelectionEnd(editable);
            if (selectionStart != -1 && selectionEnd != -1 && selectionStart == selectionEnd) {
                if (z) {
                    int iMax = Math.max(i, 0);
                    int length = editable.length();
                    if (selectionStart >= 0 && length >= selectionStart && iMax >= 0) {
                        loop0: while (true) {
                            boolean z2 = false;
                            while (true) {
                                if (iMax == 0) {
                                    break loop0;
                                }
                                selectionStart--;
                                if (selectionStart < 0) {
                                    if (!z2) {
                                        selectionStart = 0;
                                        break loop0;
                                    }
                                    break;
                                }
                                char cCharAt = editable.charAt(selectionStart);
                                if (z2) {
                                    if (Character.isHighSurrogate(cCharAt)) {
                                        iMax--;
                                    }
                                } else if (!Character.isSurrogate(cCharAt)) {
                                    iMax--;
                                } else if (!Character.isHighSurrogate(cCharAt)) {
                                    z2 = true;
                                }
                                selectionStart = -1;
                                break;
                            }
                        }
                    }
                    selectionStart = -1;
                    break;
                    int iMax2 = Math.max(i2, 0);
                    iMin = editable.length();
                    if (selectionEnd >= 0 && iMin >= selectionEnd && iMax2 >= 0) {
                        loop2: while (true) {
                            boolean z3 = false;
                            while (true) {
                                if (iMax2 != 0) {
                                    if (selectionEnd >= iMin) {
                                        if (!z3) {
                                            break loop2;
                                        }
                                        break loop2;
                                    }
                                    char cCharAt2 = editable.charAt(selectionEnd);
                                    if (z3) {
                                        if (Character.isLowSurrogate(cCharAt2)) {
                                            iMax2--;
                                            selectionEnd++;
                                        }
                                    } else if (!Character.isSurrogate(cCharAt2)) {
                                        iMax2--;
                                        selectionEnd++;
                                    } else if (!Character.isLowSurrogate(cCharAt2)) {
                                        selectionEnd++;
                                        z3 = true;
                                    }
                                    iMin = -1;
                                    break loop2;
                                }
                                iMin = selectionEnd;
                                break loop2;
                            }
                        }
                    }
                    iMin = -1;
                    break loop2;
                    if (selectionStart != -1 && iMin != -1) {
                    }
                } else {
                    selectionStart = Math.max(selectionStart - i, 0);
                    iMin = Math.min(selectionEnd + i2, editable.length());
                }
                EmojiSpan[] emojiSpanArr = (EmojiSpan[]) editable.getSpans(selectionStart, iMin, EmojiSpan.class);
                if (emojiSpanArr != null && emojiSpanArr.length > 0) {
                    for (EmojiSpan emojiSpan : emojiSpanArr) {
                        int spanStart = editable.getSpanStart(emojiSpan);
                        int spanEnd = editable.getSpanEnd(emojiSpan);
                        selectionStart = Math.min(spanStart, selectionStart);
                        iMin = Math.max(spanEnd, iMin);
                    }
                    int iMax3 = Math.max(selectionStart, 0);
                    int iMin2 = Math.min(iMin, editable.length());
                    inputConnection.beginBatchEdit();
                    editable.delete(iMax3, iMin2);
                    inputConnection.endBatchEdit();
                    return true;
                }
            }
        }
        return false;
    }

    public static boolean handleOnKeyDown(Editable editable, int i, KeyEvent keyEvent) {
        boolean zA;
        if (i != 67) {
            zA = i != 112 ? false : i.a(editable, keyEvent, true);
        } else {
            zA = i.a(editable, keyEvent, false);
        }
        if (!zA) {
            return false;
        }
        MetaKeyKeyListener.adjustMetaAfterKeypress(editable);
        return true;
    }

    public static EmojiCompat init(Context context, DefaultEmojiCompatConfig.DefaultEmojiCompatConfigFactory defaultEmojiCompatConfigFactory) {
        EmojiCompat emojiCompat;
        if (q) {
            return p;
        }
        if (defaultEmojiCompatConfigFactory == null) {
            defaultEmojiCompatConfigFactory = new DefaultEmojiCompatConfig.DefaultEmojiCompatConfigFactory(null);
        }
        Config configCreate = defaultEmojiCompatConfigFactory.create(context);
        synchronized (o) {
            try {
                if (!q) {
                    if (configCreate != null) {
                        init(configCreate);
                    }
                    q = true;
                }
                emojiCompat = p;
            } catch (Throwable th) {
                throw th;
            }
        }
        return emojiCompat;
    }

    public static boolean isConfigured() {
        return p != null;
    }

    public static EmojiCompat reset(Config config) {
        EmojiCompat emojiCompat;
        synchronized (n) {
            emojiCompat = new EmojiCompat(config);
            p = emojiCompat;
        }
        return emojiCompat;
    }

    public static void skipDefaultConfigurationLookup(boolean z) {
        synchronized (o) {
            q = z;
        }
    }

    public final boolean a() {
        return getLoadState() == 1;
    }

    public final void b(Throwable th) {
        jb jbVar = this.b;
        ArrayList arrayList = new ArrayList(jbVar.c);
        this.a.writeLock().lock();
        try {
            this.c = (byte) 2;
            arrayList.addAll(jbVar);
            jbVar.clear();
            this.a.writeLock().unlock();
            for (int i = 0; i < arrayList.size(); i++) {
                d dVar = (d) arrayList.get(i);
                dVar.b.execute(new e8((Object) dVar, (Object) th, (byte) 11));
            }
        } catch (Throwable th2) {
            this.a.writeLock().unlock();
            throw th2;
        }
    }

    public String getAssetSignature() {
        nc1.g("Not initialized yet", a());
        String strSourceSha = this.d.b.getMetadataList().sourceSha();
        return strSourceSha == null ? "" : strSourceSha;
    }

    public int getEmojiEnd(CharSequence charSequence, int i) {
        nc1.g("Not initialized yet", a());
        nc1.f(charSequence, "charSequence cannot be null");
        i iVar = this.d.a;
        iVar.getClass();
        if (i < 0 || i >= charSequence.length()) {
            return -1;
        }
        if (charSequence instanceof Spanned) {
            Spanned spanned = (Spanned) charSequence;
            EmojiSpan[] emojiSpanArr = (EmojiSpan[]) spanned.getSpans(i, i + 1, EmojiSpan.class);
            if (emojiSpanArr.length > 0) {
                return spanned.getSpanEnd(emojiSpanArr[0]);
            }
        }
        return ((k40) iVar.c(charSequence, Math.max(0, i - 16), Math.min(charSequence.length(), i + 16), Integer.MAX_VALUE, true, new k40(i))).end;
    }

    public int getEmojiMatch(CharSequence charSequence, int i) {
        nc1.g("Not initialized yet", a());
        nc1.f(charSequence, "sequence cannot be null");
        return this.d.a.b(charSequence, i);
    }

    public int getEmojiSpanIndicatorColor() {
        return this.k;
    }

    public int getEmojiStart(CharSequence charSequence, int i) {
        nc1.g("Not initialized yet", a());
        nc1.f(charSequence, "charSequence cannot be null");
        i iVar = this.d.a;
        iVar.getClass();
        if (i < 0 || i >= charSequence.length()) {
            return -1;
        }
        if (charSequence instanceof Spanned) {
            Spanned spanned = (Spanned) charSequence;
            EmojiSpan[] emojiSpanArr = (EmojiSpan[]) spanned.getSpans(i, i + 1, EmojiSpan.class);
            if (emojiSpanArr.length > 0) {
                return spanned.getSpanStart(emojiSpanArr[0]);
            }
        }
        return ((k40) iVar.c(charSequence, Math.max(0, i - 16), Math.min(charSequence.length(), i + 16), Integer.MAX_VALUE, true, new k40(i))).start;
    }

    public int getLoadState() {
        this.a.readLock().lock();
        try {
            return this.c;
        } finally {
            this.a.readLock().unlock();
        }
    }

    @Deprecated
    public boolean hasEmojiGlyph(CharSequence charSequence) {
        nc1.g("Not initialized yet", a());
        nc1.f(charSequence, "sequence cannot be null");
        i iVar = this.d.a;
        return iVar.b(charSequence, iVar.b.a.version()) == 1;
    }

    public boolean isEmojiSpanIndicatorEnabled() {
        return this.j;
    }

    public void load() {
        nc1.g("Set metadataLoadStrategy to LOAD_STRATEGY_MANUAL to execute manual loading", this.l == 1);
        if (a()) {
            return;
        }
        this.a.writeLock().lock();
        try {
            if (this.c == 0) {
                this.a.writeLock().unlock();
                return;
            }
            this.c = (byte) 0;
            this.a.writeLock().unlock();
            c cVar = this.d;
            EmojiCompat emojiCompat = cVar.c;
            try {
                emojiCompat.e.a(new b(cVar));
            } catch (Throwable th) {
                emojiCompat.b(th);
            }
        } catch (Throwable th2) {
            this.a.writeLock().unlock();
            throw th2;
        }
    }

    /* JADX WARN: Code duplicated, block: B:52:0x00b4 A[Catch: all -> 0x0096, TryCatch #1 {all -> 0x0096, blocks: (B:32:0x006e, B:35:0x0073, B:37:0x0077, B:39:0x0084, B:46:0x00a3, B:48:0x00ad, B:50:0x00b0, B:52:0x00b4, B:54:0x00c4, B:55:0x00c7, B:65:0x00e5), top: B:91:0x006e }] */
    /* JADX WARN: Code duplicated, block: B:54:0x00c4 A[Catch: all -> 0x0096, TryCatch #1 {all -> 0x0096, blocks: (B:32:0x006e, B:35:0x0073, B:37:0x0077, B:39:0x0084, B:46:0x00a3, B:48:0x00ad, B:50:0x00b0, B:52:0x00b4, B:54:0x00c4, B:55:0x00c7, B:65:0x00e5), top: B:91:0x006e }] */
    /* JADX WARN: Code duplicated, block: B:61:0x00dc  */
    /* JADX WARN: Code duplicated, block: B:86:0x0125  */
    /* JADX WARN: Code duplicated, block: B:96:? A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:98:? A[RETURN, SYNTHETIC] */
    public CharSequence process(CharSequence charSequence, int i, int i2, int i3, int i4) throws Throwable {
        boolean z;
        Throwable th;
        CharSequence charSequence2;
        int i5;
        int i6;
        EmojiSpan[] emojiSpanArr;
        int i7;
        int spanStart;
        nc1.g("Not initialized yet", a());
        nc1.e(i, "start cannot be negative");
        nc1.e(i2, "end cannot be negative");
        nc1.e(i3, "maxEmojiCount cannot be negative");
        boolean z2 = true;
        nc1.a(i <= i2, "start should be <= than end");
        e92 e92Var = null;
        if (charSequence == null) {
            return null;
        }
        nc1.a(i <= charSequence.length(), "start should be < than charSequence length");
        nc1.a(i2 <= charSequence.length(), "end should be < than charSequence length");
        if (charSequence.length() == 0 || i == i2) {
            return charSequence;
        }
        if (i4 == 1) {
            z = z2;
        } else if (i4 != 2) {
            z2 = this.g;
            z = z2;
        } else {
            z = false;
        }
        i iVar = this.d.a;
        iVar.getClass();
        boolean z3 = charSequence instanceof SpannableBuilder;
        if (z3) {
            ((SpannableBuilder) charSequence).beginBatchEdit();
        }
        if (z3) {
            e92Var = new e92((Spannable) charSequence);
            if (e92Var != null) {
                for (EmojiSpan emojiSpan : emojiSpanArr) {
                    spanStart = e92Var.b.getSpanStart(emojiSpan);
                    int spanEnd = e92Var.b.getSpanEnd(emojiSpan);
                    if (spanStart != i2) {
                        e92Var.removeSpan(emojiSpan);
                    }
                    i = Math.min(spanStart, i);
                    i2 = Math.max(spanEnd, i2);
                }
            }
            i5 = i;
            i6 = i2;
            if (i5 != i6) {
                charSequence2 = charSequence;
                if (!z3) {
                    return charSequence2;
                }
            } else {
                charSequence2 = charSequence;
                if (!z3) {
                    return charSequence2;
                }
            }
            ((SpannableBuilder) charSequence2).endBatchEdit();
            return charSequence2;
        }
        try {
            if (charSequence instanceof Spannable) {
                try {
                    e92Var = new e92((Spannable) charSequence);
                } catch (Throwable th2) {
                    th = th2;
                    charSequence2 = charSequence;
                    th = th;
                    if (!z3) {
                        throw th;
                    }
                    ((SpannableBuilder) charSequence2).endBatchEdit();
                    throw th;
                }
            } else if ((charSequence instanceof Spanned) && ((Spanned) charSequence).nextSpanTransition(i - 1, i2 + 1, EmojiSpan.class) <= i2) {
                e92Var = new e92();
                e92Var.a = false;
                e92Var.b = new SpannableString(charSequence);
            }
            if (e92Var != null && (emojiSpanArr = (EmojiSpan[]) e92Var.b.getSpans(i, i2, EmojiSpan.class)) != null && emojiSpanArr.length > 0) {
                while (i7 < r4) {
                    spanStart = e92Var.b.getSpanStart(emojiSpan);
                    int spanEnd2 = e92Var.b.getSpanEnd(emojiSpan);
                    if (spanStart != i2) {
                        e92Var.removeSpan(emojiSpan);
                    }
                    i = Math.min(spanStart, i);
                    i2 = Math.max(spanEnd2, i2);
                }
            }
            i5 = i;
            i6 = i2;
            if (i5 != i6 || i5 >= charSequence.length()) {
                charSequence2 = charSequence;
                if (!z3) {
                    return charSequence2;
                }
            } else {
                if (i3 != Integer.MAX_VALUE && e92Var != null) {
                    i3 -= ((EmojiSpan[]) e92Var.b.getSpans(0, e92Var.b.length(), EmojiSpan.class)).length;
                }
                charSequence2 = charSequence;
                try {
                    e92 e92Var2 = (e92) iVar.c(charSequence2, i5, i6, i3, z, new h(e92Var, iVar.a));
                    if (e92Var2 != null) {
                        Spannable spannable = e92Var2.b;
                        if (z3) {
                            ((SpannableBuilder) charSequence2).endBatchEdit();
                        }
                        return spannable;
                    }
                    if (!z3) {
                        return charSequence2;
                    }
                } catch (Throwable th3) {
                    th = th3;
                    th = th;
                    if (!z3) {
                        throw th;
                    }
                    ((SpannableBuilder) charSequence2).endBatchEdit();
                    throw th;
                }
            }
            ((SpannableBuilder) charSequence2).endBatchEdit();
            return charSequence2;
        } catch (Throwable th4) {
            th = th4;
            charSequence2 = charSequence;
        }
        if (!z3) {
            throw th;
        }
        ((SpannableBuilder) charSequence2).endBatchEdit();
        throw th;
    }

    public void registerInitCallback(Executor executor, InitCallback initCallback) {
        nc1.f(initCallback, "initCallback cannot be null");
        nc1.f(executor, "executor cannot be null");
        d dVar = new d(executor, initCallback);
        this.a.writeLock().lock();
        try {
            if (this.c == 1) {
                executor.execute(new k2(dVar, (byte) 15));
            } else if (this.c == 2) {
                executor.execute(new e8((Object) dVar, (Object) new IllegalStateException("Initialization failed prior to registering this callback, please add an initialization callback to the EmojiCompat.Config instead to see the cause."), (byte) 11));
            } else {
                this.b.add(dVar);
            }
        } finally {
            this.a.writeLock().unlock();
        }
    }

    public void unregisterInitCallback(InitCallback initCallback) {
        jb jbVar = this.b;
        nc1.f(initCallback, "initCallback cannot be null");
        ReentrantReadWriteLock reentrantReadWriteLock = this.a;
        reentrantReadWriteLock.writeLock().lock();
        try {
            ArrayList arrayList = new ArrayList();
            jbVar.getClass();
            eb ebVar = new eb(jbVar);
            while (ebVar.hasNext()) {
                d dVar = (d) ebVar.next();
                if (dVar.a == initCallback) {
                    arrayList.add(dVar);
                }
            }
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                jbVar.remove((d) obj);
            }
        } finally {
            reentrantReadWriteLock.writeLock().unlock();
        }
    }

    public void updateEditorInfo(EditorInfo editorInfo) {
        if (!a() || editorInfo == null) {
            return;
        }
        if (editorInfo.extras == null) {
            editorInfo.extras = new Bundle();
        }
        c cVar = this.d;
        cVar.getClass();
        editorInfo.extras.putInt(EDITOR_INFO_METAVERSION_KEY, cVar.b.a.version());
        editorInfo.extras.putBoolean(EDITOR_INFO_REPLACE_ALL_KEY, cVar.c.g);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class InitCallback {
        public void onInitialized() {
        }

        public void onFailed(Throwable th) {
        }
    }

    public static EmojiCompat reset(EmojiCompat emojiCompat) {
        EmojiCompat emojiCompat2;
        synchronized (n) {
            p = emojiCompat;
            emojiCompat2 = p;
        }
        return emojiCompat2;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Config {
        public final MetadataRepoLoader a;
        public SpanFactory b;
        public boolean c;
        public boolean d;
        public int[] e;
        public jb f;
        public boolean g;
        public int h = -16711936;
        public int i = 0;
        public GlyphChecker j = new a();

        public Config(MetadataRepoLoader metadataRepoLoader) {
            nc1.f(metadataRepoLoader, "metadataLoader cannot be null.");
            this.a = metadataRepoLoader;
        }

        public final MetadataRepoLoader getMetadataRepoLoader() {
            return this.a;
        }

        public Config registerInitCallback(Executor executor, InitCallback initCallback) {
            nc1.f(initCallback, "initCallback cannot be null");
            nc1.f(executor, "executor cannot be null");
            jb jbVar = this.f;
            if (jbVar == null) {
                jbVar = new jb(0);
                this.f = jbVar;
            }
            jbVar.add(new d(executor, initCallback));
            return this;
        }

        public Config setEmojiSpanIndicatorColor(int i) {
            this.h = i;
            return this;
        }

        public Config setEmojiSpanIndicatorEnabled(boolean z) {
            this.g = z;
            return this;
        }

        public Config setGlyphChecker(GlyphChecker glyphChecker) {
            nc1.f(glyphChecker, "GlyphChecker cannot be null");
            this.j = glyphChecker;
            return this;
        }

        public Config setMetadataLoadStrategy(int i) {
            this.i = i;
            return this;
        }

        public Config setReplaceAll(boolean z) {
            this.c = z;
            return this;
        }

        public Config setSpanFactory(SpanFactory spanFactory) {
            this.b = spanFactory;
            return this;
        }

        public Config setUseEmojiAsDefaultStyle(boolean z, List<Integer> list) {
            this.d = z;
            if (!z || list == null) {
                this.e = null;
                return this;
            }
            this.e = new int[list.size()];
            Iterator<Integer> it = list.iterator();
            int i = 0;
            while (it.hasNext()) {
                this.e[i] = it.next().intValue();
                i++;
            }
            Arrays.sort(this.e);
            return this;
        }

        public Config unregisterInitCallback(InitCallback initCallback) {
            nc1.f(initCallback, "initCallback cannot be null");
            if (this.f != null) {
                ArrayList arrayList = new ArrayList();
                jb jbVar = this.f;
                jbVar.getClass();
                eb ebVar = new eb(jbVar);
                while (ebVar.hasNext()) {
                    d dVar = (d) ebVar.next();
                    if (dVar.a == initCallback) {
                        arrayList.add(dVar);
                    }
                }
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    this.f.remove((d) obj);
                }
            }
            return this;
        }

        public Config registerInitCallback(InitCallback initCallback) {
            Handler handlerP = gw.p();
            Objects.requireNonNull(handlerP);
            registerInitCallback(new lq(handlerP, (byte) 0), initCallback);
            return this;
        }

        public Config setUseEmojiAsDefaultStyle(boolean z) {
            return setUseEmojiAsDefaultStyle(z, null);
        }
    }

    @Deprecated
    public boolean hasEmojiGlyph(CharSequence charSequence, int i) {
        nc1.g("Not initialized yet", a());
        nc1.f(charSequence, "sequence cannot be null");
        return this.d.a.b(charSequence, i) == 1;
    }

    public static EmojiCompat init(Context context) {
        return init(context, null);
    }

    public static EmojiCompat init(Config config) {
        EmojiCompat emojiCompat;
        EmojiCompat emojiCompat2 = p;
        if (emojiCompat2 != null) {
            return emojiCompat2;
        }
        synchronized (n) {
            try {
                emojiCompat = p;
                if (emojiCompat == null) {
                    emojiCompat = new EmojiCompat(config);
                    p = emojiCompat;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return emojiCompat;
    }

    public void registerInitCallback(InitCallback initCallback) {
        Handler handlerP = gw.p();
        Objects.requireNonNull(handlerP);
        registerInitCallback(new lq(handlerP, (byte) 0), initCallback);
    }

    public CharSequence process(CharSequence charSequence, int i, int i2) {
        return process(charSequence, i, i2, Integer.MAX_VALUE);
    }

    public CharSequence process(CharSequence charSequence, int i, int i2, int i3) {
        return process(charSequence, i, i2, i3, 0);
    }

    public CharSequence process(CharSequence charSequence) {
        return process(charSequence, 0, charSequence == null ? 0 : charSequence.length());
    }
}
