package androidx.emoji2.text;

import android.text.Editable;
import android.text.Selection;
import android.view.KeyEvent;
import defpackage.j40;
import defpackage.l40;
import defpackage.m40;
import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i {
    public final EmojiCompat.SpanFactory a;
    public final MetadataRepo b;
    public final EmojiCompat.GlyphChecker c;
    public final boolean d;
    public final int[] e;

    public i(MetadataRepo metadataRepo, EmojiCompat.SpanFactory spanFactory, EmojiCompat.GlyphChecker glyphChecker, boolean z, int[] iArr, Set set) {
        this.a = spanFactory;
        this.b = metadataRepo;
        this.c = glyphChecker;
        this.d = z;
        this.e = iArr;
        if (set.isEmpty()) {
            return;
        }
        Iterator it = set.iterator();
        while (it.hasNext()) {
            int[] iArr2 = (int[]) it.next();
            String str = new String(iArr2, 0, iArr2.length);
            c(str, 0, str.length(), 1, true, new l40(str));
        }
    }

    public static boolean a(Editable editable, KeyEvent keyEvent, boolean z) {
        EmojiSpan[] emojiSpanArr;
        if (KeyEvent.metaStateHasNoModifiers(keyEvent.getMetaState())) {
            int selectionStart = Selection.getSelectionStart(editable);
            int selectionEnd = Selection.getSelectionEnd(editable);
            if (selectionStart != -1 && selectionEnd != -1 && selectionStart == selectionEnd && (emojiSpanArr = (EmojiSpan[]) editable.getSpans(selectionStart, selectionEnd, EmojiSpan.class)) != null && emojiSpanArr.length > 0) {
                for (EmojiSpan emojiSpan : emojiSpanArr) {
                    int spanStart = editable.getSpanStart(emojiSpan);
                    int spanEnd = editable.getSpanEnd(emojiSpan);
                    if ((z && spanStart == selectionStart) || ((!z && spanEnd == selectionStart) || (selectionStart > spanStart && selectionStart < spanEnd))) {
                        editable.delete(spanStart, spanEnd);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public final int b(CharSequence charSequence, int i) {
        m40 m40Var = new m40(this.b.c, this.d, this.e);
        int length = charSequence.length();
        int iCharCount = 0;
        int i2 = 0;
        int i3 = 0;
        while (iCharCount < length) {
            int iCodePointAt = Character.codePointAt(charSequence, iCharCount);
            int iA = m40Var.a(iCodePointAt);
            TypefaceEmojiRasterizer typefaceEmojiRasterizer = m40Var.c.b;
            if (iA == 1) {
                iCharCount += Character.charCount(iCodePointAt);
                i3 = 0;
            } else if (iA == 2) {
                iCharCount += Character.charCount(iCodePointAt);
            } else if (iA == 3) {
                typefaceEmojiRasterizer = m40Var.d.b;
                if (typefaceEmojiRasterizer.getCompatAdded() <= i) {
                    i2++;
                }
            }
            if (typefaceEmojiRasterizer != null && typefaceEmojiRasterizer.getCompatAdded() <= i) {
                i3++;
            }
        }
        if (i2 == 0) {
            if (m40Var.a == 2 && m40Var.c.b != null && ((m40Var.f > 1 || m40Var.c()) && m40Var.c.b.getCompatAdded() <= i)) {
                return 1;
            }
            if (i3 == 0) {
                return 0;
            }
        }
        return 2;
    }

    /* JADX WARN: Code duplicated, block: B:46:0x00b4  */
    public final Object c(CharSequence charSequence, int i, int i2, int i3, boolean z, j40 j40Var) {
        int i4;
        EmojiCompat.GlyphChecker glyphChecker;
        m40 m40Var = new m40(this.b.c, this.d, this.e);
        int iCodePointAt = Character.codePointAt(charSequence, i);
        int i5 = 0;
        boolean zE = true;
        int iCharCount = i;
        loop0: while (true) {
            i4 = iCharCount;
            while (true) {
                glyphChecker = this.c;
                if (iCharCount < i2 && i5 < i3 && zE) {
                    int iA = m40Var.a(iCodePointAt);
                    if (iA == 1) {
                        iCharCount = Character.charCount(Character.codePointAt(charSequence, i4)) + i4;
                        if (iCharCount >= i2) {
                            break;
                        }
                        iCodePointAt = Character.codePointAt(charSequence, iCharCount);
                        break;
                    }
                    if (iA == 2) {
                        int iCharCount2 = Character.charCount(iCodePointAt) + iCharCount;
                        if (iCharCount2 < i2) {
                            iCodePointAt = Character.codePointAt(charSequence, iCharCount2);
                        }
                        iCharCount = iCharCount2;
                    } else if (iA == 3) {
                        if (!z) {
                            TypefaceEmojiRasterizer typefaceEmojiRasterizer = m40Var.d.b;
                            if (typefaceEmojiRasterizer.getHasGlyph() == 0) {
                                typefaceEmojiRasterizer.getSdkAdded();
                                typefaceEmojiRasterizer.setHasGlyph(glyphChecker.a(charSequence, i4, iCharCount));
                            }
                            if (typefaceEmojiRasterizer.getHasGlyph() == 2) {
                                break;
                            }
                        }
                        zE = j40Var.e(charSequence, i4, iCharCount, m40Var.d.b);
                        i5++;
                        break;
                    }
                } else {
                    break loop0;
                }
            }
        }
        if (m40Var.a == 2 && m40Var.c.b != null && ((m40Var.f > 1 || m40Var.c()) && i5 < i3 && zE)) {
            if (z) {
                j40Var.e(charSequence, i4, iCharCount, m40Var.c.b);
            } else {
                TypefaceEmojiRasterizer typefaceEmojiRasterizer2 = m40Var.c.b;
                if (typefaceEmojiRasterizer2.getHasGlyph() == 0) {
                    typefaceEmojiRasterizer2.getSdkAdded();
                    typefaceEmojiRasterizer2.setHasGlyph(glyphChecker.a(charSequence, i4, iCharCount));
                }
                if (typefaceEmojiRasterizer2.getHasGlyph() != 2) {
                    j40Var.e(charSequence, i4, iCharCount, m40Var.c.b);
                }
            }
        }
        return j40Var.a();
    }
}
