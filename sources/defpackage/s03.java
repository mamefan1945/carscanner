package defpackage;

import android.os.ParcelFileDescriptor;
import android.support.v4.media.session.PlaybackStateCompat;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.RandomAccessFile;
import java.io.SequenceInputStream;
import java.util.zip.GZIPInputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s03 {
    public static final zm2 g = new zm2("ExtractChunkTaskHandler");
    public final byte[] a = new byte[8192];
    public final iu2 b;
    public final q23 c;
    public final q23 d;
    public final j23 e;
    public final u73 f;

    public s03(iu2 iu2Var, q23 q23Var, q23 q23Var2, j23 j23Var, u73 u73Var) {
        this.b = iu2Var;
        this.c = q23Var;
        this.d = q23Var2;
        this.e = j23Var;
        this.f = u73Var;
    }

    /* JADX WARN: Code duplicated, block: B:100:0x0274  */
    /* JADX WARN: Code duplicated, block: B:101:0x0276  */
    /* JADX WARN: Code duplicated, block: B:103:0x0279 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:105:0x027d A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:106:0x028f A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:108:0x0293 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:109:0x02a2 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:111:0x02a6 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:113:0x02d1 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:116:0x02e6  */
    /* JADX WARN: Code duplicated, block: B:117:0x02e7 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:119:0x02ef A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:135:0x0393  */
    /* JADX WARN: Code duplicated, block: B:144:0x03e4 A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:153:0x03a5 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:163:0x0317 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:171:0x025b A[EDGE_INSN: B:171:0x025b->B:95:0x025b BREAK  A[LOOP:1: B:71:0x01f4->B:174:?], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:68:0x01cc A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:70:0x01f1 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:73:0x01fc A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:89:0x0249 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:90:0x0251  */
    /* JADX WARN: Code duplicated, block: B:93:0x0257 A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    /* JADX WARN: Code duplicated, block: B:97:0x025f A[Catch: all -> 0x00b3, TryCatch #1 {all -> 0x00b3, blocks: (B:11:0x004e, B:13:0x0054, B:15:0x0060, B:19:0x006a, B:28:0x0093, B:68:0x01cc, B:70:0x01f1, B:71:0x01f4, B:73:0x01fc, B:75:0x0200, B:80:0x0209, B:85:0x0217, B:87:0x0239, B:88:0x0245, B:91:0x0253, B:93:0x0257, B:95:0x025b, B:97:0x025f, B:98:0x026d, B:103:0x0279, B:105:0x027d, B:106:0x028f, B:108:0x0293, B:109:0x02a2, B:111:0x02a6, B:113:0x02d1, B:114:0x02d4, B:120:0x0300, B:117:0x02e7, B:118:0x02ee, B:119:0x02ef, B:83:0x020f, B:89:0x0249, B:35:0x00a9, B:36:0x00b2, B:40:0x00b9, B:41:0x00ba, B:42:0x00d2, B:43:0x00d3, B:45:0x0111, B:46:0x011f, B:47:0x0128, B:48:0x0129, B:50:0x0145, B:51:0x0153, B:53:0x0166, B:54:0x016b, B:57:0x0175, B:59:0x017e, B:61:0x019b, B:62:0x01a4, B:63:0x01a5, B:64:0x01c5, B:20:0x0082, B:21:0x0085, B:23:0x008b), top: B:155:0x004e, outer: #2, inners: #7 }] */
    public final void a(o03 o03Var) {
        int i;
        char c;
        InputStream sequenceInputStream;
        int i2;
        String str;
        j23 j23Var;
        uy2 uy2Var;
        File fileJ;
        ow2 ow2VarA;
        boolean z;
        File fileC;
        long length;
        File fileJ2;
        int iMin;
        int iMax;
        int i3;
        iu2 iu2Var = this.b;
        String str2 = (String) o03Var.b;
        int i4 = o03Var.c;
        long j = o03Var.d;
        String str3 = o03Var.f;
        z83 z83Var = new z83(iu2Var, str2, i4, j, str3);
        iu2Var.getClass();
        File file = new File(new File(new File(iu2Var.c(i4, str2, j), "_slices"), "_metadata"), str3);
        if (!file.exists()) {
            file.mkdirs();
        }
        try {
            ParcelFileDescriptor.AutoCloseInputStream autoCloseInputStream = o03Var.l;
            InputStream gZIPInputStream = o03Var.g != 1 ? autoCloseInputStream : new GZIPInputStream(autoCloseInputStream, 8192);
            try {
                try {
                    if (o03Var.h > 0) {
                        aw2 aw2VarB = z83Var.b();
                        int i5 = aw2VarB.e;
                        int i6 = o03Var.h;
                        if (i5 != i6 - 1) {
                            throw new t13("Trying to resume with chunk number " + i6 + " when previously processed chunk was number " + i5 + ".", o03Var.a);
                        }
                        int i7 = aw2VarB.a;
                        if (i7 != 1) {
                            if (i7 == 2) {
                                g.a("Resuming zip entry from last chunk during local file header.", new Object[0]);
                                iu2 iu2Var2 = this.b;
                                String str4 = (String) o03Var.b;
                                int i8 = o03Var.c;
                                long j2 = o03Var.d;
                                String str5 = o03Var.f;
                                iu2Var2.getClass();
                                c = 2;
                                File file2 = new File(new File(new File(new File(iu2Var2.c(i8, str4, j2), "_slices"), "_metadata"), str5), "checkpoint_ext.dat");
                                if (!file2.exists()) {
                                    throw new t13("Checkpoint extension file not found.", o03Var.a);
                                }
                                sequenceInputStream = new SequenceInputStream(new FileInputStream(file2), gZIPInputStream);
                                i = 3;
                            } else {
                                if (i7 != 3) {
                                    throw new t13("Slice checkpoint file corrupt. Unexpected FileExtractionStatus " + i7 + ".", o03Var.a);
                                }
                                g.a("Resuming central directory from last chunk.", new Object[0]);
                                long j3 = aw2VarB.c;
                                byte[] bArr = z83Var.a;
                                RandomAccessFile randomAccessFile = new RandomAccessFile(z83Var.c(), "rw");
                                try {
                                    randomAccessFile.seek(j3);
                                    do {
                                        i3 = gZIPInputStream.read(bArr);
                                        if (i3 > 0) {
                                            randomAccessFile.write(bArr, 0, i3);
                                        }
                                    } while (i3 == 8192);
                                    randomAccessFile.close();
                                    if (!(o03Var.h + 1 == o03Var.i)) {
                                        throw new t13("Chunk has ended twice during central directory. This should not be possible with chunk sizes of 50MB.", o03Var.a);
                                    }
                                    i = 3;
                                    c = 2;
                                } catch (Throwable th) {
                                    try {
                                        randomAccessFile.close();
                                    } catch (Throwable unused) {
                                    }
                                    throw th;
                                }
                            }
                            if (sequenceInputStream != null) {
                                uy2Var = new uy2(sequenceInputStream);
                                fileJ = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                                if (!fileJ.exists()) {
                                    fileJ.mkdirs();
                                }
                                do {
                                    ow2VarA = uy2Var.a();
                                    if (ow2VarA.d && !uy2Var.e) {
                                        if (ow2VarA.c == 0) {
                                            String str6 = ow2VarA.a;
                                            if (str6 == null ? false : str6.endsWith("/")) {
                                                z83Var.j(uy2Var, ow2VarA.f);
                                            } else {
                                                z83Var.i(ow2VarA.f);
                                                File file3 = new File(fileJ, ow2VarA.a);
                                                file3.getParentFile().mkdirs();
                                                FileOutputStream fileOutputStream = new FileOutputStream(file3);
                                                int i9 = uy2Var.read(this.a, 0, 8192);
                                                while (i9 > 0) {
                                                    fileOutputStream.write(this.a, 0, i9);
                                                    i9 = uy2Var.read(this.a, 0, 8192);
                                                }
                                                fileOutputStream.close();
                                            }
                                        } else {
                                            z83Var.j(uy2Var, ow2VarA.f);
                                        }
                                    }
                                    if (uy2Var.d) {
                                        break;
                                    }
                                } while (!uy2Var.e);
                                if (uy2Var.e) {
                                    g.a("Writing central directory metadata.", new Object[0]);
                                    z83Var.j(sequenceInputStream, ow2VarA.f);
                                }
                                if (o03Var.h + 1 == o03Var.i) {
                                    z = true;
                                } else {
                                    z = false;
                                }
                                if (!z) {
                                    if (ow2VarA.d) {
                                        g.a("Writing slice checkpoint for partial local file header.", new Object[0]);
                                        z83Var.g(o03Var.h, ow2VarA.f);
                                    } else if (uy2Var.e) {
                                        g.a("Writing slice checkpoint for central directory.", new Object[0]);
                                        z83Var.e(o03Var.h);
                                    } else {
                                        if (ow2VarA.c == 0) {
                                            g.a("Writing slice checkpoint for partial file.", new Object[0]);
                                            fileJ2 = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                                            if (!fileJ2.exists()) {
                                                fileJ2.mkdirs();
                                            }
                                            fileC = new File(fileJ2, ow2VarA.a);
                                            length = ow2VarA.b - uy2Var.c;
                                            if (fileC.length() != length) {
                                                throw new t13("Partial file is of unexpected size.");
                                            }
                                        } else {
                                            g.a("Writing slice checkpoint for partial unextractable file.", new Object[0]);
                                            fileC = z83Var.c();
                                            length = fileC.length();
                                        }
                                        z83Var.f(fileC.getCanonicalPath(), length, uy2Var.c, o03Var.h);
                                    }
                                }
                            }
                            gZIPInputStream.close();
                            i2 = o03Var.h;
                            if (i2 + 1 == o03Var.i) {
                                try {
                                    z83Var.h(i2);
                                } catch (IOException e) {
                                    g.b("Writing extraction finished checkpoint failed with %s.", e.getMessage());
                                    throw new t13("Writing extraction finished checkpoint failed.", e, o03Var.a);
                                }
                            }
                            zm2 zm2Var = g;
                            Integer numValueOf = Integer.valueOf(o03Var.h);
                            String str7 = o03Var.f;
                            String str8 = (String) o03Var.b;
                            Integer numValueOf2 = Integer.valueOf(o03Var.a);
                            Object[] objArr = new Object[4];
                            objArr[0] = numValueOf;
                            objArr[1] = str7;
                            objArr[c] = str8;
                            objArr[i] = numValueOf2;
                            zm2Var.d("Extraction finished for chunk %s of slice %s of pack %s of session %s.", objArr);
                            ((zm3) this.c.mo70a()).e(o03Var.a, (String) o03Var.b, o03Var.f, o03Var.h);
                            o03Var.l.close();
                            if (o03Var.k == i) {
                                hs2 hs2Var = (hs2) this.d.mo70a();
                                str = (String) o03Var.b;
                                long j4 = o03Var.j;
                                j23Var = this.e;
                                synchronized (j23Var) {
                                    double d = (((double) o03Var.h) + 1.0d) / ((double) o03Var.i);
                                    j23Var.a.put(str, Double.valueOf(d));
                                }
                                hs2Var.m.post(new cs2(hs2Var, new lv2(str, 3, 0, j4, j4, (int) Math.rint(d * 100.0d), 1, o03Var.e, this.f.a((String) o03Var.b))));
                            }
                        }
                        c = 2;
                        g.a("Resuming zip entry from last chunk during file %s.", aw2VarB.b);
                        File file4 = new File(aw2VarB.b);
                        if (!file4.exists()) {
                            throw new t13("Partial file specified in checkpoint does not exist. Corrupt directory.", o03Var.a);
                        }
                        RandomAccessFile randomAccessFile2 = new RandomAccessFile(file4, "rw");
                        randomAccessFile2.seek(aw2VarB.c);
                        long j5 = aw2VarB.d;
                        do {
                            iMin = (int) Math.min(j5, PlaybackStateCompat.ACTION_PLAY_FROM_URI);
                            iMax = Math.max(gZIPInputStream.read(this.a, 0, iMin), 0);
                            if (iMax > 0) {
                                randomAccessFile2.write(this.a, 0, iMax);
                            }
                            j5 -= (long) iMax;
                            if (j5 <= 0) {
                                break;
                            }
                        } while (iMax > 0);
                        long length2 = randomAccessFile2.length();
                        randomAccessFile2.close();
                        if (iMax != iMin) {
                            g.a("Chunk has ended while resuming the previous chunks file content.", new Object[0]);
                            i = 3;
                            z83Var.f(file4.getCanonicalPath(), length2, j5, o03Var.h);
                        } else {
                            i = 3;
                        }
                        sequenceInputStream = null;
                        if (sequenceInputStream != null) {
                            uy2Var = new uy2(sequenceInputStream);
                            fileJ = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                            if (!fileJ.exists()) {
                                fileJ.mkdirs();
                            }
                            do {
                                ow2VarA = uy2Var.a();
                                if (ow2VarA.d) {
                                }
                                if (uy2Var.d) {
                                    break;
                                    break;
                                }
                            } while (!uy2Var.e);
                            if (uy2Var.e) {
                                g.a("Writing central directory metadata.", new Object[0]);
                                z83Var.j(sequenceInputStream, ow2VarA.f);
                            }
                            if (o03Var.h + 1 == o03Var.i) {
                                z = true;
                            } else {
                                z = false;
                            }
                            if (!z) {
                                if (ow2VarA.d) {
                                    g.a("Writing slice checkpoint for partial local file header.", new Object[0]);
                                    z83Var.g(o03Var.h, ow2VarA.f);
                                } else if (uy2Var.e) {
                                    g.a("Writing slice checkpoint for central directory.", new Object[0]);
                                    z83Var.e(o03Var.h);
                                } else {
                                    if (ow2VarA.c == 0) {
                                        g.a("Writing slice checkpoint for partial file.", new Object[0]);
                                        fileJ2 = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                                        if (!fileJ2.exists()) {
                                            fileJ2.mkdirs();
                                        }
                                        fileC = new File(fileJ2, ow2VarA.a);
                                        length = ow2VarA.b - uy2Var.c;
                                        if (fileC.length() != length) {
                                            throw new t13("Partial file is of unexpected size.");
                                        }
                                    } else {
                                        g.a("Writing slice checkpoint for partial unextractable file.", new Object[0]);
                                        fileC = z83Var.c();
                                        length = fileC.length();
                                    }
                                    z83Var.f(fileC.getCanonicalPath(), length, uy2Var.c, o03Var.h);
                                }
                            }
                        }
                        gZIPInputStream.close();
                        i2 = o03Var.h;
                        if (i2 + 1 == o03Var.i) {
                            z83Var.h(i2);
                        }
                        zm2 zm2Var2 = g;
                        Integer numValueOf3 = Integer.valueOf(o03Var.h);
                        String str9 = o03Var.f;
                        String str10 = (String) o03Var.b;
                        Integer numValueOf4 = Integer.valueOf(o03Var.a);
                        Object[] objArr2 = new Object[4];
                        objArr2[0] = numValueOf3;
                        objArr2[1] = str9;
                        objArr2[c] = str10;
                        objArr2[i] = numValueOf4;
                        zm2Var2.d("Extraction finished for chunk %s of slice %s of pack %s of session %s.", objArr2);
                        ((zm3) this.c.mo70a()).e(o03Var.a, (String) o03Var.b, o03Var.f, o03Var.h);
                        o03Var.l.close();
                        if (o03Var.k == i) {
                            hs2 hs2Var2 = (hs2) this.d.mo70a();
                            str = (String) o03Var.b;
                            long j6 = o03Var.j;
                            j23Var = this.e;
                            synchronized (j23Var) {
                                double d2 = (((double) o03Var.h) + 1.0d) / ((double) o03Var.i);
                                j23Var.a.put(str, Double.valueOf(d2));
                                hs2Var2.m.post(new cs2(hs2Var2, new lv2(str, 3, 0, j6, j6, (int) Math.rint(d2 * 100.0d), 1, o03Var.e, this.f.a((String) o03Var.b))));
                            }
                        }
                    }
                    i = 3;
                    c = 2;
                    o03Var.l.close();
                } catch (IOException unused2) {
                    zm2 zm2Var3 = g;
                    Integer numValueOf5 = Integer.valueOf(o03Var.h);
                    String str11 = o03Var.f;
                    String str12 = (String) o03Var.b;
                    Object[] objArr3 = new Object[i];
                    objArr3[0] = numValueOf5;
                    objArr3[1] = str11;
                    objArr3[c] = str12;
                    zm2Var3.e("Could not close file for chunk %s of slice %s of pack %s.", objArr3);
                }
                sequenceInputStream = gZIPInputStream;
                if (sequenceInputStream != null) {
                    uy2Var = new uy2(sequenceInputStream);
                    fileJ = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                    if (!fileJ.exists()) {
                        fileJ.mkdirs();
                    }
                    do {
                        ow2VarA = uy2Var.a();
                        if (ow2VarA.d) {
                        }
                        if (uy2Var.d) {
                            break;
                            break;
                        }
                    } while (!uy2Var.e);
                    if (uy2Var.e) {
                        g.a("Writing central directory metadata.", new Object[0]);
                        z83Var.j(sequenceInputStream, ow2VarA.f);
                    }
                    if (o03Var.h + 1 == o03Var.i) {
                        z = true;
                    } else {
                        z = false;
                    }
                    if (!z) {
                        if (ow2VarA.d) {
                            g.a("Writing slice checkpoint for partial local file header.", new Object[0]);
                            z83Var.g(o03Var.h, ow2VarA.f);
                        } else if (uy2Var.e) {
                            g.a("Writing slice checkpoint for central directory.", new Object[0]);
                            z83Var.e(o03Var.h);
                        } else {
                            if (ow2VarA.c == 0) {
                                g.a("Writing slice checkpoint for partial file.", new Object[0]);
                                fileJ2 = this.b.j((String) o03Var.b, o03Var.c, o03Var.d, o03Var.f);
                                if (!fileJ2.exists()) {
                                    fileJ2.mkdirs();
                                }
                                fileC = new File(fileJ2, ow2VarA.a);
                                length = ow2VarA.b - uy2Var.c;
                                if (fileC.length() != length) {
                                    throw new t13("Partial file is of unexpected size.");
                                }
                            } else {
                                g.a("Writing slice checkpoint for partial unextractable file.", new Object[0]);
                                fileC = z83Var.c();
                                length = fileC.length();
                            }
                            z83Var.f(fileC.getCanonicalPath(), length, uy2Var.c, o03Var.h);
                        }
                    }
                }
                gZIPInputStream.close();
                i2 = o03Var.h;
                if (i2 + 1 == o03Var.i) {
                    z83Var.h(i2);
                }
                zm2 zm2Var4 = g;
                Integer numValueOf6 = Integer.valueOf(o03Var.h);
                String str13 = o03Var.f;
                String str14 = (String) o03Var.b;
                Integer numValueOf7 = Integer.valueOf(o03Var.a);
                Object[] objArr4 = new Object[4];
                objArr4[0] = numValueOf6;
                objArr4[1] = str13;
                objArr4[c] = str14;
                objArr4[i] = numValueOf7;
                zm2Var4.d("Extraction finished for chunk %s of slice %s of pack %s of session %s.", objArr4);
                ((zm3) this.c.mo70a()).e(o03Var.a, (String) o03Var.b, o03Var.f, o03Var.h);
                if (o03Var.k == i) {
                    hs2 hs2Var3 = (hs2) this.d.mo70a();
                    str = (String) o03Var.b;
                    long j7 = o03Var.j;
                    j23Var = this.e;
                    synchronized (j23Var) {
                        double d3 = (((double) o03Var.h) + 1.0d) / ((double) o03Var.i);
                        j23Var.a.put(str, Double.valueOf(d3));
                        hs2Var3.m.post(new cs2(hs2Var3, new lv2(str, 3, 0, j7, j7, (int) Math.rint(d3 * 100.0d), 1, o03Var.e, this.f.a((String) o03Var.b))));
                    }
                }
            } catch (Throwable th2) {
                try {
                    gZIPInputStream.close();
                } catch (Throwable unused3) {
                }
                throw th2;
            }
        } catch (IOException e2) {
            g.b("IOException during extraction %s.", e2.getMessage());
            throw new t13("Error extracting chunk " + o03Var.h + " of slice " + o03Var.f + " of pack " + ((String) o03Var.b) + " of session " + o03Var.a + ".", e2, o03Var.a);
        }
    }
}
