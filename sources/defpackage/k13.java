package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k13 extends pw2 {
    @Override // defpackage.pw2
    public final boolean A(p13 p13Var, m13 m13Var, m13 m13Var2) {
        synchronized (p13Var) {
            try {
                if (p13Var.c != m13Var) {
                    return false;
                }
                p13Var.c = m13Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // defpackage.pw2
    public final e13 s(r43 r43Var) {
        e13 e13Var;
        e13 e13Var2 = e13.d;
        synchronized (r43Var) {
            try {
                e13Var = r43Var.b;
                if (e13Var != e13Var2) {
                    r43Var.b = e13Var2;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return e13Var;
    }

    @Override // defpackage.pw2
    public final m13 u(r43 r43Var) {
        m13 m13Var;
        m13 m13Var2 = m13.c;
        synchronized (r43Var) {
            try {
                m13Var = r43Var.c;
                if (m13Var != m13Var2) {
                    r43Var.c = m13Var2;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return m13Var;
    }

    @Override // defpackage.pw2
    public final void v(m13 m13Var, m13 m13Var2) {
        m13Var.b = m13Var2;
    }

    @Override // defpackage.pw2
    public final void w(m13 m13Var, Thread thread) {
        m13Var.a = thread;
    }

    @Override // defpackage.pw2
    public final boolean y(r43 r43Var, e13 e13Var, e13 e13Var2) {
        synchronized (r43Var) {
            try {
                if (r43Var.b != e13Var) {
                    return false;
                }
                r43Var.b = e13Var2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // defpackage.pw2
    public final boolean z(p13 p13Var, Object obj, Object obj2) {
        synchronized (p13Var) {
            try {
                if (p13Var.a != obj) {
                    return false;
                }
                p13Var.a = obj2;
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
